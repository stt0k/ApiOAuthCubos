using ApiOAuthCubos.Helpers;
using ApiOAuthCubos.Models;
using ApiOAuthCubos.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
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

        [HttpPost("Register")]
        public async Task<ActionResult> RegisterUsuario(Usuario user)
        {
            await repo.CreateUsuarioAsync(user.Nombre, user.Email, user.Pass, user.Avatar);
            return Ok();
        }

        [Authorize]
        [HttpGet("Perfil")]
        public async Task<ActionResult<ClienteModel>> GetPerfil()
        {
            ClienteModel model = helperUser.GetUser();
            return model;
        }

        [Authorize]
        [HttpGet("PerfilImagen")]
        public async Task<ActionResult<ClienteModel>> GetPerfilImagen()
        {
            ClienteModel model = helperUser.GetUser();
            var userblob = await this.repo.PerfilUsuarioBlobAsync(model.IdUsuario);
            return userblob;
        }

        [HttpPost("Login")]
        public async Task<ActionResult> LoginUser(LoginModel model)
        {
            Usuario user = await this.repo.LoginUserAsync(model.Email, model.Pass);
            if (user == null)
            {
                return Unauthorized();
            }
            else
            {
                SigningCredentials credentials = new SigningCredentials(this.helper.GetKeyToken(), SecurityAlgorithms.HmacSha256);
                ClienteModel modelEmp = new ClienteModel();
                modelEmp.IdUsuario = user.IdUsuario;
                modelEmp.Nombre = user.Nombre;
                modelEmp.Email = user.Email;
                modelEmp.Avatar = user.Avatar;

                string jsonEmpleado =
                    JsonConvert.SerializeObject(modelEmp);
                string jsonCrifado =
                    HelperCryptography.EncryptString(jsonEmpleado);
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

                return Ok(new { response = new JwtSecurityTokenHandler().WriteToken(token) });
            }
        }
    }
}
