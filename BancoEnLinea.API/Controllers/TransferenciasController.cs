using BancoEnLinea.BW.Interfaces.BW;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BancoEnLinea.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TransferenciasController : ControllerBase
    {
        private readonly ITransferenciaBW _bw;

        public TransferenciasController(ITransferenciaBW bw)
        {
            _bw = bw;
        }

        [HttpPost("precheck")]
        public async Task<IActionResult> PreCheck(
            int clienteId,
            string cuentaOrigen,
            string cuentaDestino,
            decimal monto)
        {
            var result = await _bw.PreCheckAsync(clienteId, cuentaOrigen, cuentaDestino, monto);

            if (!result.ok)
                return BadRequest(new { error = result.error });

            return Ok(result.preview);
        }

        [HttpPost]
        public async Task<IActionResult> Crear(
            int clienteId,
            string cuentaOrigen,
            string cuentaDestino,
            decimal monto)
        {
            var key = Request.Headers["Idempotency-Key"].ToString();

            var result = await _bw.CrearTransferenciaAsync(
                clienteId, cuentaOrigen, cuentaDestino, monto, key);

            if (!result.ok)
                return BadRequest(new { error = result.error });

            return Ok(result.transferencia);
        }
    }
}
