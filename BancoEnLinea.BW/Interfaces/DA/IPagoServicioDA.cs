using BancoEnLinea.BC.Modelos;

namespace BancoEnLinea.BW.Interfaces.DA
{
    public interface IPagoServicioDA
    {
        Task<PagoServicio?> ObtenerPorReferenciaAsync(string referencia);
        Task<PagoServicio> CrearProgramadoAsync(PagoServicio pago);
        Task<PagoServicio> EjecutarPagoAsync(PagoServicio pago);
        Task<List<PagoServicio>> ObtenerProgramadosPendientesAsync(DateTime fecha);
    }
}
