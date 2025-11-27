using BancoEnLinea.BC.Modelos;
using BancoEnLinea.BW.Interfaces.BW;
using BancoEnLinea.BW.Interfaces.DA;

namespace BancoEnLinea.BW.CU
{
    public class GestionClienteBW : IClienteBW
    {
        private readonly IClienteDA clienteDA;

        public GestionClienteBW(IClienteDA clienteDA)
        {
            this.clienteDA = clienteDA;
        }

        public Task<bool> RegistrarCliente(Cliente cliente)
        {
            return clienteDA.RegistrarCliente(cliente);
        }

        public Task<bool> ActualizarCliente(Cliente cliente)
        {
            return clienteDA.ActualizarCliente(cliente);
        }

        public Task<List<Cliente>> ObtenerClientes()
        {
            return clienteDA.ObtenerTodos();
        }
    }
}
