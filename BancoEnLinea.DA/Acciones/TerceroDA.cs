using BancoEnLinea.BC.Modelos;
using BancoEnLinea.BW.Interfaces.DA;
using BancoEnLinea.DA.Config;
using Microsoft.EntityFrameworkCore;

namespace BancoEnLinea.DA.Acciones
{
    public class TerceroDA : ITerceroDA
    {
        private readonly BancoContext bancoContext;

        public TerceroDA(BancoContext bancoContext)
        {
            this.bancoContext = bancoContext;
        }

        public async Task<bool> RegistrarTercero(Tercero tercero)
        {
            try
            {
                bancoContext.Terceros.Add(tercero);
                await bancoContext.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<List<Tercero>> ObtenerPorCliente(int clienteId)
        {
            return await bancoContext.Terceros
                .Where(t => t.ClienteId == clienteId)
                .ToListAsync();
        }

        public async Task<Tercero> ObtenerPorId(int id)
        {
            return await bancoContext.Terceros
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<bool> ActualizarTercero(Tercero tercero)
        {
            try
            {
                bancoContext.Terceros.Update(tercero);
                await bancoContext.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> EliminarTercero(Tercero tercero)
        {
            try
            {
                bancoContext.Terceros.Remove(tercero);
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
