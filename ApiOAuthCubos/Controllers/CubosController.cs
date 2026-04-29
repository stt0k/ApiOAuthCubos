using ApiOAuthCubos.Helpers;
using ApiOAuthCubos.Models;
using ApiOAuthCubos.Repositories;
using Microsoft.AspNetCore.Authorization;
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

        // GET /api/Cubos
        [HttpGet]
        public async Task<ActionResult<List<Cubo>>> GetCubos()
        {
            return await repo.GetCubosAsync();
        }

        // GET /api/Cubos/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Cubo>> GetCubo(int id)
        {
            Cubo cubo = await this.repo.GetCuboAsync(id);
            if (cubo == null) return NotFound();
            return Ok(cubo);
        }

        // GET /api/Cubos/CubosMarca/{marca}
        [HttpGet("CubosMarca/{marca}")]
        public async Task<ActionResult<List<Cubo>>> GetCubosMarca(string marca)
        {
            return await repo.GetCuboByMarcaAsync(marca);
        }

        // GET /api/Cubos/Marcas
        [HttpGet("Marcas")]
        public async Task<ActionResult<List<string>>> GetMarcas()
        {
            return await repo.GetMarcasAsync();
        }
    }
}
