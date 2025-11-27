using BancoEnLinea.BC.Modelos;
using BancoEnLinea.BW.Interfaces.BW;
using BancoEnLinea.BW.Interfaces.DA;

namespace BancoEnLinea.BW.CU
{
    public class GestionTerceroBW : ITerceroBW
    {
        private readonly ITerceroDA terceroDA;
        private readonly ICuentaDA cuentaDA;

        public GestionTerceroBW(ITerceroDA terceroDA, ICuentaDA cuentaDA)
        {
            this.terceroDA = terceroDA;
            this.cuentaDA = cuentaDA;
        }

        public async Task<bool> RegistrarTercero(
            int clienteId,
            string alias,
            string banco,
            Moneda moneda,
            string numeroCuenta,
            string pais)
        {
            if (string.IsNullOrWhiteSpace(alias) || alias.Length < 3 || alias.Length > 30)
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(numeroCuenta))
            {
                return false;
            }

            // Regla: alias único por cliente
            var existentes = await terceroDA.ObtenerPorCliente(clienteId);
            if (existentes.Any(t => t.Alias.Equals(alias, StringComparison.OrdinalIgnoreCase)))
            {
                return false;
            }

            // Regla: no permitir registrar una cuenta propia como tercero
            var cuentasCliente = await cuentaDA.ObtenerPorCliente(clienteId);
            if (cuentasCliente.Any(c => c.NumeroCuenta == numeroCuenta))
            {
                return false;
            }

            var tercero = new Tercero
            {
                Alias = alias,
                Banco = banco,
                Moneda = moneda,
                NumeroCuenta = numeroCuenta,
                Pais = pais,
                Activo = true, // o false si quieres simular confirmación aparte
                ClienteId = clienteId
            };

            return await terceroDA.RegistrarTercero(tercero);
        }

        public async Task<List<Tercero>> ObtenerTercerosCliente(
            int clienteId,
            string? filtroAlias,
            string? filtroBanco,
            string? filtroPais)
        {
            var lista = await terceroDA.ObtenerPorCliente(clienteId);

            if (!string.IsNullOrWhiteSpace(filtroAlias))
            {
                lista = lista
                    .Where(t => t.Alias.Contains(filtroAlias, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (!string.IsNullOrWhiteSpace(filtroBanco))
            {
                lista = lista
                    .Where(t => t.Banco.Contains(filtroBanco, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (!string.IsNullOrWhiteSpace(filtroPais))
            {
                lista = lista
                    .Where(t => t.Pais.Contains(filtroPais, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            return lista;
        }

        public async Task<bool> ActualizarAlias(
            int clienteId,
            int terceroId,
            string nuevoAlias)
        {
            if (string.IsNullOrWhiteSpace(nuevoAlias) || nuevoAlias.Length < 3 || nuevoAlias.Length > 30)
            {
                return false;
            }

            var tercero = await terceroDA.ObtenerPorId(terceroId);
            if (tercero == null || tercero.ClienteId != clienteId)
            {
                return false;
            }

            var existentes = await terceroDA.ObtenerPorCliente(clienteId);
            if (existentes.Any(t => t.Id != terceroId &&
                t.Alias.Equals(nuevoAlias, StringComparison.OrdinalIgnoreCase)))
            {
                return false;
            }

            tercero.Alias = nuevoAlias;
            return await terceroDA.ActualizarTercero(tercero);
        }

        public async Task<bool> EliminarTercero(int clienteId, int terceroId)
        {
            var tercero = await terceroDA.ObtenerPorId(terceroId);
            if (tercero == null || tercero.ClienteId != clienteId)
            {
                return false;
            }

            // Aquí podrías validar que no tenga transferencias programadas, etc.

            return await terceroDA.EliminarTercero(tercero);
        }
    }
}
