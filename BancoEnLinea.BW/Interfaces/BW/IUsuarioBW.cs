using BancoEnLinea.BC.Modelos;

namespace BancoEnLinea.BW.Interfaces.BW
{
    public interface IUsuarioBW
    {
        Task<bool> RegistrarUsuario(Usuario usuario, string contrasena, string identificacionCliente);
        Task<Usuario> Login(string correo, string contrasena);
    }
}
