using BancoEnLinea.BC.Modelos;
using BancoEnLinea.BW.Interfaces.BW;
using BancoEnLinea.BW.Interfaces.DA;

namespace BancoEnLinea.BW.CU
{
    public class PagoServicioBW : IPagoServicioBW
    {
        private readonly IProveedorDA _proveedorDA;
        private readonly IPagoServicioDA _pagoDA;
        private readonly ICuentaDA _cuentaDA;

        public PagoServicioBW(
            IProveedorDA proveedorDA,
            IPagoServicioDA pagoDA,
            ICuentaDA cuentaDA)
        {
            _proveedorDA = proveedorDA;
            _pagoDA = pagoDA;
            _cuentaDA = cuentaDA;
        }

        public async Task<(bool ok, string? error, object? preview)>
            PreCheckAsync(int clienteId, int proveedorId, string contrato, string cuentaOrigen, decimal monto)
        {
            if (monto <= 0)
                return (false, "El monto debe ser mayor a 0.", null);

            var proveedor = await _proveedorDA.ObtenerPorIdAsync(proveedorId);
            if (proveedor == null)
                return (false, "Proveedor no existe", null);

            if (contrato.Length < proveedor.MinContrato || contrato.Length > proveedor.MaxContrato)
                return (false, "Número de contrato no válido", null);

            var cuenta = await _cuentaDA.ObtenerPorNumeroAsync(cuentaOrigen);
            if (cuenta == null || cuenta.ClienteId != clienteId)
                return (false, "Cuenta origen inválida", null);

            if (cuenta.Saldo < monto)
                return (false, "Saldo insuficiente", null);

            var preview = new
            {
                Proveedor = proveedor.Nombre,
                Monto = monto,
                SaldoAntes = cuenta.Saldo,
                SaldoDespues = cuenta.Saldo - monto
            };

            return (true, null, preview);
        }

        public async Task<(bool ok, string? error, PagoServicio? pago)>
            CrearPagoAsync(int clienteId, int proveedorId, string contrato, string cuentaOrigen, decimal monto, bool programado, DateTime? fechaProgramada)
        {
            var pre = await PreCheckAsync(clienteId, proveedorId, contrato, cuentaOrigen, monto);

            if (!pre.ok)
                return (false, pre.error, null);

            var pago = new PagoServicio
            {
                ClienteId = clienteId,
                ProveedorId = proveedorId,
                NumeroContrato = contrato,
                CuentaOrigen = cuentaOrigen,
                Monto = monto,
                FechaSolicitud = DateTime.Now,
                EsProgramado = programado,
                FechaProgramada = programado ? fechaProgramada : null,
                Estado = programado ? "Programado" : "Pendiente",
                NumeroReferencia = Guid.NewGuid().ToString("N").Substring(0, 12)
            };

            if (programado)
            {
                var creado = await _pagoDA.CrearProgramadoAsync(pago);
                return (true, null, creado);
            }

            try
            {
                var ejecutado = await _pagoDA.EjecutarPagoAsync(pago);
                return (true, null, ejecutado);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        public async Task ProcesarProgramadosAsync()
        {
            var pendientes = await _pagoDA.ObtenerProgramadosPendientesAsync(DateTime.Now);

            foreach (var p in pendientes)
            {
                try
                {
                    await _pagoDA.EjecutarPagoAsync(p);
                    p.Estado = "Exitoso";
                }
                catch
                {
                    p.Estado = "Fallido";
                }
            }
        }
    }
}
