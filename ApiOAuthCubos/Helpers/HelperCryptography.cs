using Azure.Security.KeyVault.Secrets;
using System.Security.Cryptography;
using System.Text;

namespace ApiOAuthCubos.Helpers
{
    public static class HelperCryptography
    {
        private static IConfiguration configuration;
        private static SecretClient secretclient;
        private static string passwd;
        public static void Initialize(IConfiguration config, SecretClient client)
        {
            configuration = config;
            secretclient = client;
        }
        public static void GetSecrets()
        {
            // Only retrieve the Key secret. Remove Salt and Random usage.
            KeyVaultSecret secretKey = secretclient.GetSecret("Key");
            passwd = secretKey.Value;
        }

        public static string EncryptString(string dato)
        {
            GetSecrets();

            byte[] key = EncriptarPassword(passwd);
            string res = EncryptString(key, dato);
            return res;
        }

        public static string DecryptString(string dato)
        {
            GetSecrets();

            byte[] key = EncriptarPassword(passwd);
            string res = DecryptString(key, dato);
            return res;
        }

        private static string EncryptString(byte[] key, string plainText)
        {
            byte[] iv = new byte[16];
            byte[] array;

            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;

                ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);

                using (MemoryStream memoryStream = new MemoryStream())
                {
                    using (CryptoStream cryptoStream = new CryptoStream((Stream)memoryStream, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter streamWriter = new StreamWriter((Stream)cryptoStream))
                        {
                            streamWriter.Write(plainText);
                        }

                        array = memoryStream.ToArray();
                    }
                }
            }

            return Convert.ToBase64String(array);
        }

        private static byte[] EncriptarPassword(string contenido)
        {
            // Derive a 32-byte key from the provided content using SHA256
            using (SHA256 objsha = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(contenido ?? string.Empty);
                return objsha.ComputeHash(bytes);
            }
        }

        private static string DecryptString(byte[] key, string cipherText)
        {
            byte[] iv = new byte[16];
            byte[] buffer = Convert.FromBase64String(cipherText);

            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;
                ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);

                using (MemoryStream memoryStream = new MemoryStream(buffer))
                {
                    using (CryptoStream cryptoStream = new CryptoStream((Stream)memoryStream, decryptor, CryptoStreamMode.Read))
                    {
                        using (StreamReader streamReader = new StreamReader((Stream)cryptoStream))
                        {
                            return streamReader.ReadToEnd();
                        }
                    }
                }
            }
        }
    }
}
