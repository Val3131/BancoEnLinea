using BancoEnLinea.BC.Modelos;
using BancoEnLinea.BW.Interfaces.BW;
using BancoEnLinea.BW.Interfaces.DA;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BancoEnLinea.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class TercerosController : ControllerBase
    {
        private readonly ITerceroBW terceroBW;
        private readonly IUsuarioDA usuarioDA;

        public TercerosController(ITerceroBW terceroBW, IUsuarioDA usuarioDA)
        {
            this.terceroBW = terceroBW;
            this.usuarioDA = usuarioDA;
        }

        private async Task<int?> ObtenerClienteIdActual()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
            {
                return null;
            }

            if (!int.TryParse(userIdClaim.Value, out var usuarioId))
            {
                return null;
            }

            var usuario = await usuarioDA.ObtenerPorId(usuarioId);
            return usuario?.ClienteId;
        }

        public class RegistrarTerceroRequest
        {
            public string Alias { get; set; }
            public string Banco { get; set; }
            public string Moneda { get; set; }
            public string NumeroCuenta { get; set; }
            public string Pais { get; set; }
        }

        public class ActualizarAliasRequest
        {
            public string Alias { get; set; }
        }

        // Crear tercero (Cliente)
        [HttpPost]
        [Authorize(Roles = "Cliente")]
        public async Task<IActionResult> RegistrarTercero([FromBody] RegistrarTerceroRequest request)
        {
            var clienteId = await ObtenerClienteIdActual();
            if (clienteId == null)
            {
                return Unauthorized();
            }

            if (!Enum.TryParse<Moneda>(request.Moneda, true, out var moneda))
            {
                return BadRequest("Moneda inválida");
            }

            var ok = await terceroBW.RegistrarTercero(
                clienteId.Value,
                request.Alias,
                request.Banco,
                moneda,
                request.NumeroCuenta,
                request.Pais);

            if (!ok)
            {
                return BadRequest("No se pudo registrar el tercero (reglas de negocio).");
            }

            return Ok(true);
        }

        // Listar terceros del cliente
        [HttpGet]
        [Authorize(Roles = "Cliente")]
        public async Task<IActionResult> ObtenerMisTerceros(
            [FromQuery] string? alias,
            [FromQuery] string? banco,
            [FromQuery] string? pais)
        {
            var clienteId = await ObtenerClienteIdActual();
            if (clienteId == null)
            {
                return Unauthorized();
            }

            var lista = await terceroBW.ObtenerTercerosCliente(
                clienteId.Value,
                alias,
                banco,
                pais);

            return Ok(lista);
        }

        // Actualizar alias
        [HttpPut("{id}/alias")]
        [Authorize(Roles = "Cliente")]
        public async Task<IActionResult> ActualizarAlias(int id, [FromBody] ActualizarAliasRequest request)
        {
            var clienteId = await ObtenerClienteIdActual();
            if (clienteId == null)
            {
                return Unauthorized();
            }

            var ok = await terceroBW.ActualizarAlias(
                clienteId.Value,
                id,
                request.Alias);

            if (!ok)
            {
                return BadRequest("No se pudo actualizar el alias.");
            }

            return Ok(true);
        }

        // Eliminar tercero
        [HttpDelete("{id}")]
        [Authorize(Roles = "Cliente")]
        public async Task<IActionResult> EliminarTercero(int id)
        {
            var clienteId = await ObtenerClienteIdActual();
            if (clienteId == null)
            {
                return Unauthorized();
            }

            var ok = await terceroBW.EliminarTercero(clienteId.Value, id);

            if (!ok)
            {
                return BadRequest("No se pudo eliminar el tercero.");
            }

            return Ok(true);
        }
    }
}
