using ApiOAuthCubos.Helpers;
using ApiOAuthCubos.Models;
using ApiOAuthCubos.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace ApiOAuthCubos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private RepositoryCubos repo;
        private HelperActionServicesOAuth helper;
        private HelperUserToken helperUser;

        public AuthController(RepositoryCubos repo, HelperActionServicesOAuth helper, HelperUserToken helperUser)
        {
            this.repo = repo;
            this.helper = helper;
            this.helperUser = helperUser;
        }

        // POST /api/Auth/Login
        [HttpPost("Login")]
        public async Task<ActionResult> LoginUser(LoginModel model)
        {
            Usuario user = await this.repo.LoginUserAsync(model.Email, model.Password);
            if (user == null)
            {
                return Unauthorized();
            }

            // Get profile model which resolves avatar to full URL or base64
            ClienteModel modelEmp = await this.repo.PerfilUsuarioBlobAsync(user.IdUsuario);

            SigningCredentials credentials = new SigningCredentials(this.helper.GetKeyToken(), SecurityAlgorithms.HmacSha256);

            string jsonEmpleado = JsonConvert.SerializeObject(modelEmp);
            string jsonCrifado = HelperCryptography.EncryptString(jsonEmpleado);
            Claim[] info = new[]
            {
                new Claim("UserData", jsonCrifado)
            };
            JwtSecurityToken token = new JwtSecurityToken(
                claims: info,
                 issuer: this.helper.Issuer,
                audience: this.helper.Audience,
                signingCredentials: credentials,
                expires: DateTime.UtcNow.AddMinutes(20),
                notBefore: DateTime.UtcNow
            );

            string tokenString = new JwtSecurityTokenHandler().WriteToken(token);

            // Return token in several common properties so frontends using different keys work
            return Ok(new { token = tokenString, access_token = tokenString, response = tokenString });
        }

        // POST /api/Auth/Close
        [Authorize]
        [HttpPost("Close")]
        public ActionResult Close()
        {
            // No server-side logout with JWT; client should discard token
            return Ok(new { message = "Token must be discarded by client" });
        }
    }
}
