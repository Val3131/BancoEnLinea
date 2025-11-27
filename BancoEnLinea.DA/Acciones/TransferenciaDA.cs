using BancoEnLinea.BC.Modelos;
using BancoEnLinea.BW.Interfaces.DA;
using BancoEnLinea.DA.Config;
using Microsoft.EntityFrameworkCore;

namespace BancoEnLinea.DA.Acciones
{
    public class TransferenciaDA : ITransferenciaDA
    {
        private readonly BancoContext _context;

        public TransferenciaDA(BancoContext context)
        {
            _context = context;
        }

        public Task<Transferencia?> ObtenerPorIdempotencyKeyAsync(string key)
        {
            return _context.Transferencias
                .FirstOrDefaultAsync(t => t.IdempotencyKey == key);
        }

        public Task<List<Transferencia>> ObtenerProgramadasPendientesAsync(DateTime fecha)
        {
            return _context.Transferencias
                .Where(t => t.EsProgramada &&
                            t.Estado == "Programada" &&
                            t.FechaProgramada <= fecha)
                .ToListAsync();
        }

        public async Task<Transferencia> CrearProgramadaAsync(Transferencia t)
        {
            _context.Transferencias.Add(t);
            await _context.SaveChangesAsync();
            return t;
        }

        public async Task<Transferencia> EjecutarTransferenciaAsync(Transferencia t)
        {
            using var trx = await _context.Database.BeginTransactionAsync();

            var origen = await _context.Cuentas
                .FirstAsync(c => c.NumeroCuenta == t.CuentaOrigen);

            var destino = await _context.Cuentas
                .FirstAsync(c => c.NumeroCuenta == t.CuentaDestino);

            if (origen.Saldo < (t.Monto + t.Comision))
                throw new Exception("Saldo insuficiente.");

            origen.Saldo -= (t.Monto + t.Comision);
            destino.Saldo += t.Monto;

            _context.Transferencias.Add(t);

            await _context.SaveChangesAsync();
            await trx.CommitAsync();

            return t;
        }
    }
}
