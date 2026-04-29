using ApiOAuthCubos.Models;
using Newtonsoft.Json;
using System.Security.Claims;

namespace ApiOAuthCubos.Helpers
{
    public class HelperUserToken
    {
        private IHttpContextAccessor contextAccessor;
        public HelperUserToken(IHttpContextAccessor contextAccessor)
        {
            this.contextAccessor = contextAccessor;
        }

        public ClienteModel GetUser()
        {
            Claim claim = this.contextAccessor.HttpContext.User.FindFirst(x => x.Type == "UserData");
            string json = claim.Value;
            string jsonUser = HelperCryptography.DecryptString(json);
            ClienteModel model = JsonConvert.DeserializeObject<ClienteModel>(jsonUser);
            return model;
        }

    }
}
