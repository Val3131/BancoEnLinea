using BancoEnLinea.BC.Modelos;
using BancoEnLinea.BW.Interfaces.BW;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BancoEnLinea.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class ClientesController : ControllerBase
    {
        private readonly IClienteBW clienteBW;

        public ClientesController(IClienteBW clienteBW)
        {
            this.clienteBW = clienteBW;
        }

        [HttpPost]
        [Authorize(Roles = "Administrador,Gestor")]
        public async Task<IActionResult> RegistrarCliente([FromBody] Cliente cliente)
        {
            var resultado = await clienteBW.RegistrarCliente(cliente);

            if (!resultado)
            {
                return StatusCode(500, "Error al registrar el cliente");
            }

            return Ok(true);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Administrador,Gestor")]
        public async Task<IActionResult> ActualizarCliente(int id, [FromBody] Cliente cliente)
        {
            cliente.Id = id;
            var resultado = await clienteBW.ActualizarCliente(cliente);

            if (!resultado)
            {
                return StatusCode(500, "Error al actualizar el cliente");
            }

            return Ok(true);
        }

        [HttpGet]
        [Authorize(Roles = "Administrador,Gestor")]
        public async Task<ActionResult<List<Cliente>>> ObtenerClientes()
        {
            var clientes = await clienteBW.ObtenerClientes();
            return Ok(clientes);
        }
    }
}
