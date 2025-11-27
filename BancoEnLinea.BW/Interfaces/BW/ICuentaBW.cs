using BancoEnLinea.BC.Modelos;

namespace BancoEnLinea.BW.Interfaces.BW
{
    public interface ICuentaBW
    {
        Task<bool> AbrirCuenta(
            string identificacionCliente,
            TipoCuenta tipo,
            Moneda moneda,
            decimal saldoInicial);

        Task<List<Cuenta>> ObtenerCuentasCliente(int clienteId);

        Task<List<Cuenta>> BuscarCuentas(
            int? clienteId,
            TipoCuenta? tipo,
            Moneda? moneda,
            EstadoCuenta? estado);

        Task<bool> CambiarEstadoCuenta(int cuentaId, EstadoCuenta nuevoEstado);
    }
}
