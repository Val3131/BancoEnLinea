using BancoEnLinea.BC.Modelos;
using BancoEnLinea.BW.Interfaces.DA;
using BancoEnLinea.DA.Config;
using Microsoft.EntityFrameworkCore;

namespace BancoEnLinea.DA.Acciones
{
    public class UsuarioDA : IUsuarioDA
    {
        private readonly BancoContext bancoContext;

        public UsuarioDA(BancoContext bancoContext)
        {
            this.bancoContext = bancoContext;
        }

        public async Task<Usuario> ObtenerPorCorreo(string correo)
        {
            return await bancoContext.Usuarios
                .Include(u => u.Cliente)
                .FirstOrDefaultAsync(u => u.Correo == correo);
        }

        public async Task<bool> RegistrarUsuario(Usuario usuario)
        {
            try
            {
                bancoContext.Usuarios.Add(usuario);
                await bancoContext.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> ActualizarUsuario(Usuario usuario)
        {
            try
            {
                bancoContext.Usuarios.Update(usuario);
                await bancoContext.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<Usuario> ObtenerPorId(int id)
        {
            return await bancoContext.Usuarios
                .Include(u => u.Cliente)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

    }
}
