using BancoEnLinea.BC.Modelos;

namespace BancoEnLinea.BW.Interfaces.DA
{
    public interface IUsuarioDA
    {
        Task<Usuario> ObtenerPorCorreo(string correo);
        Task<Usuario> ObtenerPorId(int id);
        Task<bool> RegistrarUsuario(Usuario usuario);
        Task<bool> ActualizarUsuario(Usuario usuario);
    }
}
