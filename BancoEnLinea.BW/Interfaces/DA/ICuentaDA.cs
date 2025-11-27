using BancoEnLinea.BC.Modelos;

namespace BancoEnLinea.BW.Interfaces.DA
{
    public interface ICuentaDA
    {
        Task<bool> RegistrarCuenta(Cuenta cuenta);
        Task<List<Cuenta>> ObtenerPorCliente(int clienteId);
        Task<List<Cuenta>> ObtenerFiltradas(
            int? clienteId,
            TipoCuenta? tipo,
            Moneda? moneda,
            EstadoCuenta? estado);
        Task<Cuenta> ObtenerPorId(int id);
        Task<bool> ActualizarCuenta(Cuenta cuenta);
        Task<Cuenta?> ObtenerPorNumeroAsync(string numeroCuenta);

    }
}
