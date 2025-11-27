using BancoEnLinea.BC.Modelos;
using BancoEnLinea.BW.Interfaces.DA;
using BancoEnLinea.DA.Config;
using Microsoft.EntityFrameworkCore;

namespace BancoEnLinea.DA.Acciones
{
    public class PagoServicioDA : IPagoServicioDA
    {
        private readonly BancoContext _context;

        public PagoServicioDA(BancoContext context)
        {
            _context = context;
        }

        public Task<PagoServicio?> ObtenerPorReferenciaAsync(string referencia)
        {
            return _context.PagosServicios
                .FirstOrDefaultAsync(p => p.NumeroReferencia == referencia);
        }

        public async Task<PagoServicio> CrearProgramadoAsync(PagoServicio pago)
        {
            _context.PagosServicios.Add(pago);
            await _context.SaveChangesAsync();
            return pago;
        }

        public Task<List<PagoServicio>> ObtenerProgramadosPendientesAsync(DateTime fecha)
        {
            return _context.PagosServicios
                .Where(p => p.EsProgramado &&
                            p.Estado == "Programado" &&
                            p.FechaProgramada <= fecha)
                .ToListAsync();
        }

        public async Task<PagoServicio> EjecutarPagoAsync(PagoServicio pago)
        {
            using var trx = await _context.Database.BeginTransactionAsync();

            var cuenta = await _context.Cuentas
                .FirstAsync(c => c.NumeroCuenta == pago.CuentaOrigen);

            if (cuenta.Saldo < pago.Monto)
                throw new Exception("Saldo insuficiente");

            cuenta.Saldo -= pago.Monto;

            pago.Estado = "Exitoso";
            pago.FechaEjecucion = DateTime.Now;

            await _context.SaveChangesAsync();
            await trx.CommitAsync();

            return pago;
        }
    }
}
