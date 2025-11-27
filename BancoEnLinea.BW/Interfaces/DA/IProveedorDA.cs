using BancoEnLinea.BC.Modelos;

namespace BancoEnLinea.BW.Interfaces.DA
{
    public interface IProveedorDA
    {
        Task<Proveedor?> ObtenerPorIdAsync(int id);
        Task<List<Proveedor>> ObtenerTodosAsync();
        Task<Proveedor> CrearAsync(Proveedor p);
    }
}
