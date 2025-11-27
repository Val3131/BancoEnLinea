using BancoEnLinea.BC.Modelos;

namespace BancoEnLinea.BW.Interfaces.BW
{
    public interface IPagoServicioBW
    {
        Task<(bool ok, string? error, object? preview)>
            PreCheckAsync(int clienteId, int proveedorId, string contrato, string cuentaOrigen, decimal monto);

        Task<(bool ok, string? error, PagoServicio? pago)>
            CrearPagoAsync(int clienteId, int proveedorId, string contrato, string cuentaOrigen, decimal monto, bool programado, DateTime? fechaProgramada);

        Task ProcesarProgramadosAsync();
    }
}
