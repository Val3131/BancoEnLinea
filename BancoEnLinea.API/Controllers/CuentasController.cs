using BancoEnLinea.BC.Modelos;
using BancoEnLinea.BW.Interfaces.BW;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BancoEnLinea.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class CuentasController : ControllerBase
    {
        private readonly ICuentaBW cuentaBW;
        private readonly IClienteBW clienteBW;

        public CuentasController(ICuentaBW cuentaBW, IClienteBW clienteBW)
        {
            this.cuentaBW = cuentaBW;
            this.clienteBW = clienteBW;
        }

        public class AperturaCuentaRequest
        {
            public string IdentificacionCliente { get; set; }
            public string Tipo { get; set; }      // "Ahorros", "Corriente"...
            public string Moneda { get; set; }    // "CRC", "USD"
            public decimal SaldoInicial { get; set; }
        }

        // RF-B1: Apertura de cuentas (Admin/Gestor)
        [HttpPost("abrir")]
        [Authorize(Roles = "Administrador,Gestor")]
        public async Task<IActionResult> AbrirCuenta([FromBody] AperturaCuentaRequest request)
        {
            if (!Enum.TryParse<TipoCuenta>(request.Tipo, true, out var tipo))
            {
                return BadRequest("Tipo de cuenta inválido");
            }

            if (!Enum.TryParse<Moneda>(request.Moneda, true, out var moneda))
            {
                return BadRequest("Moneda inválida");
            }

            var resultado = await cuentaBW.AbrirCuenta(
                request.IdentificacionCliente,
                tipo,
                moneda,
                request.SaldoInicial);

            if (!resultado)
            {
                return BadRequest("No se pudo abrir la cuenta (regla de negocio o datos inválidos).");
            }

            return Ok(true);
        }

        // RF-B2: Cuentas de un cliente (vista del cliente propio)
        [HttpGet("mias")]
        [Authorize(Roles = "Cliente")]
        public async Task<IActionResult> ObtenerMisCuentas()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
            {
                return Unauthorized();
            }

            // Nota: aquí podríamos ir a BW para obtener el clienteId a partir del usuario.
            // Para mantenerlo simple, asumiremos que el clienteId viene en otro claim,
            // o esto se puede ajustar conectándolo con IUsuarioDA.

            return StatusCode(501, "Este endpoint se puede implementar después con el mapeo Usuario->Cliente.");
        }

        // RF-B2: Búsqueda de cuentas (Admin/Gestor)
        [HttpGet]
        [Authorize(Roles = "Administrador,Gestor")]
        public async Task<IActionResult> BuscarCuentas(
            [FromQuery] int? clienteId,
            [FromQuery] string? tipo,
            [FromQuery] string? moneda,
            [FromQuery] string? estado)
        {
            TipoCuenta? tipoEnum = null;
            Moneda? monedaEnum = null;
            EstadoCuenta? estadoEnum = null;

            if (!string.IsNullOrWhiteSpace(tipo) &&
                Enum.TryParse<TipoCuenta>(tipo, true, out var tparsed))
            {
                tipoEnum = tparsed;
            }

            if (!string.IsNullOrWhiteSpace(moneda) &&
                Enum.TryParse<Moneda>(moneda, true, out var mparsed))
            {
                monedaEnum = mparsed;
            }

            if (!string.IsNullOrWhiteSpace(estado) &&
                Enum.TryParse<EstadoCuenta>(estado, true, out var eparsed))
            {
                estadoEnum = eparsed;
            }

            var cuentas = await cuentaBW.BuscarCuentas(clienteId, tipoEnum, monedaEnum, estadoEnum);
            return Ok(cuentas);
        }

        // RF-B3: Bloqueo / cierre (solo Admin)
        [HttpPut("{id}/estado")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> CambiarEstado(int id, [FromQuery] string nuevoEstado)
        {
            if (!Enum.TryParse<EstadoCuenta>(nuevoEstado, true, out var estadoEnum))
            {
                return BadRequest("Estado inválido");
            }

            var resultado = await cuentaBW.CambiarEstadoCuenta(id, estadoEnum);

            if (!resultado)
            {
                return BadRequest("No se pudo cambiar el estado (reglas de negocio).");
            }

            return Ok(true);
        }
    }
}
