using Azure.Storage.Blobs;
using Azure.Storage;
using Azure.Storage.Sas;

namespace ApiOAuthCubos.Services
{
    public class ServiceStorageBlob
    {
        private BlobServiceClient client;
        private string connectionString;

        public ServiceStorageBlob(BlobServiceClient client, string connectionString)
        {
            this.client = client;
            this.connectionString = connectionString;
        }
        public string GetContainerUrl(string containerName)
        {
            BlobContainerClient containerClient = this.client.GetBlobContainerClient(containerName);

            return containerClient.Uri.AbsoluteUri;
        }

        public string GetBlobUrl(string containerName, string blobName)
        {
            BlobContainerClient containerClient = this.client.GetBlobContainerClient(containerName);
            BlobClient blobClient = containerClient.GetBlobClient(blobName);
            return blobClient.Uri.AbsoluteUri;
        }

        public string GetBlobSasUrl(string containerName, string blobName, int validMinutes = 60)
        {
            // parse account name and key from connection string
            var (accountName, accountKey) = ParseAccountFromConnectionString(this.connectionString);
            if (string.IsNullOrEmpty(accountName) || string.IsNullOrEmpty(accountKey))
            {
                // fallback to public url if no key available
                return GetBlobUrl(containerName, blobName);
            }

            StorageSharedKeyCredential credential = new StorageSharedKeyCredential(accountName, accountKey);

            BlobSasBuilder sasBuilder = new BlobSasBuilder
            {
                BlobContainerName = containerName,
                BlobName = blobName,
                Resource = "b",
                ExpiresOn = DateTimeOffset.UtcNow.AddMinutes(validMinutes)
            };

            sasBuilder.SetPermissions(BlobSasPermissions.Read);

            var sas = sasBuilder.ToSasQueryParameters(credential).ToString();

            BlobContainerClient containerClient = this.client.GetBlobContainerClient(containerName);
            BlobClient blobClient = containerClient.GetBlobClient(blobName);

            return blobClient.Uri + "?" + sas;
        }

        private (string accountName, string accountKey) ParseAccountFromConnectionString(string conn)
        {
            if (string.IsNullOrEmpty(conn)) return (null, null);
            string accountName = null;
            string accountKey = null;
            var parts = conn.Split(';', StringSplitOptions.RemoveEmptyEntries);
            foreach (var part in parts)
            {
                var kv = part.Split('=', 2);
                if (kv.Length != 2) continue;
                var key = kv[0].Trim();
                var value = kv[1].Trim();
                if (key.Equals("AccountName", StringComparison.OrdinalIgnoreCase)) accountName = value;
                if (key.Equals("AccountKey", StringComparison.OrdinalIgnoreCase)) accountKey = value;
            }
            return (accountName, accountKey);
        }
    }
}
