using BancoEnLinea.BC.Modelos;
using BancoEnLinea.BW.Interfaces.BW;
using BancoEnLinea.BW.Interfaces.DA;

namespace BancoEnLinea.BW.CU
{
    public class GestionCuentaBW : ICuentaBW
    {
        private readonly ICuentaDA cuentaDA;
        private readonly IClienteDA clienteDA;

        public GestionCuentaBW(ICuentaDA cuentaDA, IClienteDA clienteDA)
        {
            this.cuentaDA = cuentaDA;
            this.clienteDA = clienteDA;
        }

        public async Task<bool> AbrirCuenta(
            string identificacionCliente,
            TipoCuenta tipo,
            Moneda moneda,
            decimal saldoInicial)
        {
            if (saldoInicial < 0)
            {
                return false;
            }

            var cliente = await clienteDA.ObtenerPorIdentificacion(identificacionCliente);
            if (cliente == null)
            {
                return false;
            }

            var cuentasCliente = await cuentaDA.ObtenerPorCliente(cliente.Id);

            var cuentasMismoTipoMoneda = cuentasCliente
                .Where(c => c.Tipo == tipo && c.Moneda == moneda)
                .Count();

            if (cuentasMismoTipoMoneda >= 3)
            {
                // Regla: máximo 3 cuentas del mismo tipo y moneda por cliente
                return false;
            }

            var nuevaCuenta = new Cuenta
            {
                NumeroCuenta = GenerarNumeroCuenta(), // 12 dígitos
                Tipo = tipo,
                Moneda = moneda,
                Estado = EstadoCuenta.Activa,
                Saldo = saldoInicial,
                ClienteId = cliente.Id
            };

            return await cuentaDA.RegistrarCuenta(nuevaCuenta);
        }

        public Task<List<Cuenta>> ObtenerCuentasCliente(int clienteId)
        {
            return cuentaDA.ObtenerPorCliente(clienteId);
        }

        public Task<List<Cuenta>> BuscarCuentas(
            int? clienteId,
            TipoCuenta? tipo,
            Moneda? moneda,
            EstadoCuenta? estado)
        {
            return cuentaDA.ObtenerFiltradas(clienteId, tipo, moneda, estado);
        }

        public async Task<bool> CambiarEstadoCuenta(int cuentaId, EstadoCuenta nuevoEstado)
        {
            var cuenta = await cuentaDA.ObtenerPorId(cuentaId);
            if (cuenta == null)
            {
                return false;
            }

            if (nuevoEstado == EstadoCuenta.Cerrada && cuenta.Saldo != 0)
            {
                // No se puede cerrar si el saldo es distinto de cero
                return false;
            }

            cuenta.Estado = nuevoEstado;

            return await cuentaDA.ActualizarCuenta(cuenta);
        }

        private string GenerarNumeroCuenta()
        {
            // Muy simple: 12 dígitos aleatorios
            var random = new Random();
            var numeros = new char[12];
            for (int i = 0; i < numeros.Length; i++)
            {
                numeros[i] = (char)('0' + random.Next(0, 10));
            }
            return new string(numeros);
        }
    }
}
