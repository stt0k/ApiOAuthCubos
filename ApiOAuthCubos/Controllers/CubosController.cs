using ApiOAuthCubos.Helpers;
using ApiOAuthCubos.Models;
using ApiOAuthCubos.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiOAuthCubos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CubosController : ControllerBase
    {
        private RepositoryCubos repo;
        private HelperUserToken helper;

        public CubosController(RepositoryCubos repo, HelperUserToken helper)
        {
            this.repo = repo;
            this.helper = helper;
        }

        [HttpGet("Cubos")]
        public async Task<ActionResult<List<Cubo>>> GetCubos()
        {
            return await repo.GetCubosAsync();
        }

        [Authorize]
        [HttpGet("CubosImagenes")]
        public async Task<ActionResult<List<Cubo>>> GetCubosImagenes()
        {
            return await repo.GetCubosBlobAsync();
        }

        [HttpGet("CubosByMarca")]
        public async Task<ActionResult<List<Cubo>>> GetCubosByMarca(string marca)
        {
            return await repo.GetCuboByMarcaAsync(marca);
        }

        [Authorize("PedidosUsusario")]
        public async Task<ActionResult<List<Pedido>>> GetPedidosUsuario()
        {
            ClienteModel model = this.helper.GetUser();
            var compras = await this.repo.GetCompraUsuarioAsync(model.IdUsuario);
            return Ok(compras);
        }

        [Authorize]
        [HttpPost("HacerPedido")]
        public async Task<ActionResult> HacerPedido(List<int> idsZapatillas)
        {
            ClienteModel model = this.helper.GetUser();

            if (idsZapatillas == null || idsZapatillas.Count == 0)
            {
                return BadRequest("Selecciona mas de una zapatilla");
            }

            await this.repo.RealizarPedido(model.IdUsuario, idsZapatillas);

            return Ok(new
            {
                message = "Compra realizada",
                userId = model.IdUsuario,
                items = idsZapatillas.Count
            });
        }
    }
}
