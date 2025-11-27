using BancoEnLinea.BC.Modelos;
using BancoEnLinea.BW.Interfaces.DA;
using BancoEnLinea.DA.Config;
using Microsoft.EntityFrameworkCore;

namespace BancoEnLinea.DA.Acciones
{
    public class CuentaDA : ICuentaDA
    {
        private readonly BancoContext bancoContext;

        public CuentaDA(BancoContext bancoContext)
        {
            this.bancoContext = bancoContext;
        }

        public async Task<bool> RegistrarCuenta(Cuenta cuenta)
        {
            try
            {
                bancoContext.Cuentas.Add(cuenta);
                await bancoContext.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<List<Cuenta>> ObtenerPorCliente(int clienteId)
        {
            return await bancoContext.Cuentas
                .Where(c => c.ClienteId == clienteId)
                .ToListAsync();
        }

        public async Task<List<Cuenta>> ObtenerFiltradas(
            int? clienteId,
            TipoCuenta? tipo,
            Moneda? moneda,
            EstadoCuenta? estado)
        {
            var query = bancoContext.Cuentas.AsQueryable();

            if (clienteId.HasValue)
            {
                query = query.Where(c => c.ClienteId == clienteId.Value);
            }

            if (tipo.HasValue)
            {
                query = query.Where(c => c.Tipo == tipo.Value);
            }

            if (moneda.HasValue)
            {
                query = query.Where(c => c.Moneda == moneda.Value);
            }

            if (estado.HasValue)
            {
                query = query.Where(c => c.Estado == estado.Value);
            }

            return await query.ToListAsync();
        }

        public async Task<Cuenta> ObtenerPorId(int id)
        {
            return await bancoContext.Cuentas
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<bool> ActualizarCuenta(Cuenta cuenta)
        {
            try
            {
                bancoContext.Cuentas.Update(cuenta);
                await bancoContext.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
