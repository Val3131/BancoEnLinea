using BancoEnLinea.BC.Modelos;
using BancoEnLinea.BC.ReglasDeNegocio;
using BancoEnLinea.BW.Interfaces.BW;
using BancoEnLinea.BW.Interfaces.DA;
using BCrypt.Net;

namespace BancoEnLinea.BW.CU
{
    public class GestionUsuarioBW : IUsuarioBW
    {
        private readonly IUsuarioDA usuarioDA;
        private readonly IClienteDA clienteDA;

        public GestionUsuarioBW(IUsuarioDA usuarioDA, IClienteDA clienteDA)
        {
            this.usuarioDA = usuarioDA;
            this.clienteDA = clienteDA;
        }

        public async Task<bool> RegistrarUsuario(Usuario usuario, string contrasena, string identificacionCliente)
        {
            if (!ReglasDeUsuario.ContrasenaEsValida(contrasena))
            {
                return false;
            }

            var cliente = await clienteDA.ObtenerPorIdentificacion(identificacionCliente);
            if (cliente == null || cliente.Usuario != null)
            {
                return false;
            }

            usuario.ContrasenaHash = BCrypt.Net.BCrypt.HashPassword(contrasena);
            usuario.ClienteId = cliente.Id;

            return await usuarioDA.RegistrarUsuario(usuario);
        }

        public async Task<Usuario> Login(string correo, string contrasena)
        {
            var usuario = await usuarioDA.ObtenerPorCorreo(correo);

            if (usuario == null)
            {
                return null;
            }

            if (usuario.BloqueadoHasta.HasValue && usuario.BloqueadoHasta > DateTime.Now)
            {
                return null;
            }

            var correcto = BCrypt.Net.BCrypt.Verify(contrasena, usuario.ContrasenaHash);

            if (!correcto)
            {
                usuario.IntentosFallidos++;

                if (usuario.IntentosFallidos > 5)
                {
                    usuario.BloqueadoHasta = DateTime.Now.AddMinutes(15);
                }

                await usuarioDA.ActualizarUsuario(usuario);
                return null;
            }

            usuario.IntentosFallidos = 0;
            usuario.BloqueadoHasta = null;
            await usuarioDA.ActualizarUsuario(usuario);

            return usuario;
        }
    }
}
