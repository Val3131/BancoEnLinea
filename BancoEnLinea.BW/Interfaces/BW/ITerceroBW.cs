using BancoEnLinea.BC.Modelos;

namespace BancoEnLinea.BW.Interfaces.BW
{
    public interface ITerceroBW
    {
        Task<bool> RegistrarTercero(
            int clienteId,
            string alias,
            string banco,
            Moneda moneda,
            string numeroCuenta,
            string pais);

        Task<List<Tercero>> ObtenerTercerosCliente(
            int clienteId,
            string? filtroAlias,
            string? filtroBanco,
            string? filtroPais);

        Task<bool> ActualizarAlias(
            int clienteId,
            int terceroId,
            string nuevoAlias);

        Task<bool> EliminarTercero(int clienteId, int terceroId);
    }
}
