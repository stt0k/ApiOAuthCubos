using ApiOAuthCubos.Helpers;
using ApiOAuthCubos.Models;
using ApiOAuthCubos.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiOAuthCubos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuariosController : ControllerBase
    {
        private RepositoryCubos repo;
        private HelperUserToken helperUser;

        public UsuariosController(RepositoryCubos repo, HelperUserToken helperUser)
        {
            this.repo = repo;
            this.helperUser = helperUser;
        }

        // GET /api/Usuarios/Perfil
        [Authorize]
        [HttpGet("Perfil")]
        public async Task<ActionResult<ClienteModel>> GetPerfil()
        {
            ClienteModel model = this.helperUser.GetUser();
            var perfil = await this.repo.PerfilUsuarioBlobAsync(model.IdUsuario);
            return Ok(perfil);
        }

        // GET /api/Usuarios/ComprasUsuario
        [Authorize]
        [HttpGet("ComprasUsuario")]
        public async Task<ActionResult<List<Pedido>>> GetComprasUsuario()
        {
            ClienteModel model = this.helperUser.GetUser();
            var compras = await this.repo.GetCompraUsuarioAsync(model.IdUsuario);
            return Ok(compras);
        }

        // POST /api/Usuarios/RealizarPedido/{idcubo}
        [Authorize]
        [HttpPost("RealizarPedido/{idcubo}")]
        public async Task<ActionResult> RealizarPedido(int idcubo)
        {
            ClienteModel model = this.helperUser.GetUser();
            await this.repo.RealizarPedido(model.IdUsuario, new List<int> { idcubo });
            return Ok(new { message = "Pedido creado", userId = model.IdUsuario, idCubo = idcubo });
        }

        // POST /api/Usuarios/CrearUsuario
        [HttpPost("CrearUsuario")]
        public async Task<ActionResult> CrearUsuario(Usuario user)
        {
            // Avatar should be a base64 string (data URI or raw base64). Store as provided.
            await this.repo.CreateUsuarioAsync(user.Nombre, user.Email, user.Pass, user.Avatar);
            return Ok(new { message = "Usuario creado" });
        }
    }
}
