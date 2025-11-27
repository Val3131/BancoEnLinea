using BancoEnLinea.BW.Interfaces.BW;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BancoEnLinea.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class PagosController : ControllerBase
    {
        private readonly IPagoServicioBW _bw;

        public PagosController(IPagoServicioBW bw)
        {
            _bw = bw;
        }

        [HttpPost("precheck")]
        public async Task<IActionResult> PreCheck(
            int clienteId,
            int proveedorId,
            string contrato,
            string cuentaOrigen,
            decimal monto)
        {
            var result = await _bw.PreCheckAsync(clienteId, proveedorId, contrato, cuentaOrigen, monto);

            if (!result.ok)
                return BadRequest(new { error = result.error });

            return Ok(result.preview);
        }

        [HttpPost]
        public async Task<IActionResult> CrearPago(
            int clienteId,
            int proveedorId,
            string contrato,
            string cuentaOrigen,
            decimal monto,
            bool programado = false,
            DateTime? fechaProgramada = null)
        {
            var result = await _bw.CrearPagoAsync(clienteId, proveedorId, contrato, cuentaOrigen, monto, programado, fechaProgramada);

            if (!result.ok)
                return BadRequest(new { error = result.error });

            return Ok(result.pago);
        }
    }
}
