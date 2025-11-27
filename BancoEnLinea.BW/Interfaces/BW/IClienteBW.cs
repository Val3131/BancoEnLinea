using BancoEnLinea.BC.Modelos;

namespace BancoEnLinea.BW.Interfaces.BW
{
    public interface IClienteBW
    {
        Task<bool> RegistrarCliente(Cliente cliente);
        Task<bool> ActualizarCliente(Cliente cliente);
        Task<List<Cliente>> ObtenerClientes();
    }
}
