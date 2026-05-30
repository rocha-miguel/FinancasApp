using FinancasApp.API.Dtos.Requests;
using FinancasApp.API.Dtos.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FinancasApp.API.Controllers {
    [Route("api/v1/[controller]")]
    [ApiController]
    public class CategoriasController : ControllerBase {

        [HttpPost]
        public async Task<IActionResult> CriarAsync([FromBody] CategoriaRequestDto request) {

            return Ok();
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> AtualizarAsync(Guid id, [FromBody] CategoriaRequestDto request) {

            return Ok();

        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletarAsync(Guid id) {

            return Ok();
        }

        [HttpGet]
        [ProducesResponseType(typeof(List<CategoriaResponseDto>), 200)]
        public async Task<IActionResult> ListarTodosAsync(
            [FromQuery] int pagina = 1,
            [FromQuery] int quantidade = 10
            ) {

            return Ok();
        }

        [ProducesResponseType(typeof(CategoriaResponseDto), 200)]
        [HttpGet("{id}")]
        public async Task<IActionResult> ObterPorIdAsync(Guid id) {

            return Ok();
        }
    }
}
