using BancoEnLinea.BC.Modelos;

namespace BancoEnLinea.BW.Interfaces.DA
{
    public interface IClienteDA
    {
        Task<bool> RegistrarCliente(Cliente cliente);
        Task<bool> ActualizarCliente(Cliente cliente);
        Task<Cliente> ObtenerPorIdentificacion(string identificacion);
        Task<List<Cliente>> ObtenerTodos();
    }
}
