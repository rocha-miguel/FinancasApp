using FinancasApp.API.Dtos.Requests;
using FinancasApp.API.Dtos.Responses;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FinancasApp.API.Controllers {
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ContasController : ControllerBase {

        [HttpPost]
        public async Task<IActionResult> CriarAsync([FromBody] ContaRequestDto request) {

            return Ok();
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> AtualizarAsync(Guid id, [FromBody] ContaRequestDto request) {

            return Ok();

        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletarAsync(Guid id) {

            return Ok();
        }

        [HttpGet]
        [ProducesResponseType(typeof(List<ContaResponseDto>), 200)]
        public async Task<IActionResult> ListarTodosAsync(
            [FromQuery] DateOnly dataMin,
            [FromQuery] DateOnly dataMax,
            [FromQuery] int pagina = 1,
            [FromQuery] int quantidade = 10
            ) {

            return Ok();
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ContaResponseDto), 200)]
        public async Task<IActionResult> ObterPorIdAsync(Guid id) {

            return Ok();
        }
    }
}
