using BancoEnLinea.BC.Modelos;
using BancoEnLinea.BW.Interfaces.DA;
using BancoEnLinea.DA.Config;
using Microsoft.EntityFrameworkCore;

namespace BancoEnLinea.DA.Acciones
{
    public class ClienteDA : IClienteDA
    {
        private readonly BancoContext bancoContext;

        public ClienteDA(BancoContext bancoContext)
        {
            this.bancoContext = bancoContext;
        }

        public async Task<bool> RegistrarCliente(Cliente cliente)
        {
            try
            {
                bancoContext.Clientes.Add(cliente);
                await bancoContext.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> ActualizarCliente(Cliente cliente)
        {
            try
            {
                bancoContext.Clientes.Update(cliente);
                await bancoContext.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<Cliente> ObtenerPorIdentificacion(string identificacion)
        {
            return await bancoContext.Clientes
                .Include(c => c.Usuario)
                .FirstOrDefaultAsync(c => c.Identificacion == identificacion);
        }

        public async Task<List<Cliente>> ObtenerTodos()
        {
            return await bancoContext.Clientes.ToListAsync();
        }
    }
}
