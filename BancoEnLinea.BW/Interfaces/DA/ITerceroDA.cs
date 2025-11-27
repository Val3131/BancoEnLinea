using BancoEnLinea.BC.Modelos;

namespace BancoEnLinea.BW.Interfaces.DA
{
    public interface ITerceroDA
    {
        Task<bool> RegistrarTercero(Tercero tercero);
        Task<List<Tercero>> ObtenerPorCliente(int clienteId);
        Task<Tercero> ObtenerPorId(int id);
        Task<bool> ActualizarTercero(Tercero tercero);
        Task<bool> EliminarTercero(Tercero tercero);
    }
}
