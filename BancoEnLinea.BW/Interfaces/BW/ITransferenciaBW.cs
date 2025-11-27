using BancoEnLinea.BC.Modelos;

namespace BancoEnLinea.BW.Interfaces.BW
{
    public interface ITransferenciaBW
    {
        Task<(bool ok, string? error, object? preview)>
            PreCheckAsync(int clienteId, string cuentaOrigen, string cuentaDestino, decimal monto);

        Task<(bool ok, string? error, Transferencia? transferencia)>
            CrearTransferenciaAsync(int clienteId, string cuentaOrigen, string cuentaDestino, decimal monto, string idempotencyKey);

        Task ProcesarProgramadasAsync();
    }
}
