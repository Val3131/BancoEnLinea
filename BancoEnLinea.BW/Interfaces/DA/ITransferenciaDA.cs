using BancoEnLinea.BC.Modelos;

namespace BancoEnLinea.BW.Interfaces.DA
{
    public interface ITransferenciaDA
    {
        Task<Transferencia?> ObtenerPorIdempotencyKeyAsync(string key);

        Task<List<Transferencia>> ObtenerProgramadasPendientesAsync(DateTime fecha);

        Task<Transferencia> CrearProgramadaAsync(Transferencia t);

        Task<Transferencia> EjecutarTransferenciaAsync(Transferencia t);
    }
}
