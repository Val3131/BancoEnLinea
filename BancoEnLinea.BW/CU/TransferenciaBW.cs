using BancoEnLinea.BC.Modelos;
using BancoEnLinea.BW.Interfaces.BW;
using BancoEnLinea.BW.Interfaces.DA;

namespace BancoEnLinea.BW.CU
{
    public class TransferenciaBW : ITransferenciaBW
    {
        private readonly ICuentaDA _cuentaDA;
        private readonly ITerceroDA _terceroDA;
        private readonly ITransferenciaDA _transferenciaDA;

        private const decimal COMISION = 0.005m;
        private const decimal LIMITE_DIARIO = 1000000m;
        private const decimal UMBRAL_ALTO_VALOR = 500000m;

        public TransferenciaBW(
            ICuentaDA cuentaDA,
            ITerceroDA terceroDA,
            ITransferenciaDA transferenciaDA)
        {
            _cuentaDA = cuentaDA;
            _terceroDA = terceroDA;
            _transferenciaDA = transferenciaDA;
        }

        public async Task<(bool ok, string? error, object? preview)>
            PreCheckAsync(int clienteId, string cuentaOrigen, string cuentaDestino, decimal monto)
        {
            if (monto <= 0)
                return (false, "El monto debe ser mayor a cero", null);

            var cuenta = await _cuentaDA.ObtenerPorNumeroAsync(cuentaOrigen);
            if (cuenta == null || cuenta.ClienteId != clienteId || cuenta.Estado != "Activa")
                return (false, "Cuenta origen inválida", null);

            var tercero = await _terceroDA.ObtenerPorCuentaAsync(cuentaDestino, clienteId);
            if (tercero == null || !tercero.Confirmado)
                return (false, "El tercero no está confirmado", null);

            decimal comision = monto * COMISION;
            decimal total = monto + comision;

            if (cuenta.Saldo < total)
                return (false, "Saldo insuficiente", null);

            var preview = new
            {
                CuentaOrigen = cuentaOrigen,
                CuentaDestino = cuentaDestino,
                Monto = monto,
                Comision = comision,
                TotalDebitar = total,
                SaldoAntes = cuenta.Saldo,
                SaldoDespues = cuenta.Saldo - total
            };

            return (true, null, preview);
        }

        public async Task<(bool ok, string? error, Transferencia? transferencia)>
            CrearTransferenciaAsync(int clienteId, string cuentaOrigen, string cuentaDestino, decimal monto, string idempotencyKey)
        {
            if (string.IsNullOrEmpty(idempotencyKey))
                return (false, "Debe enviar Idempotency-Key", null);

            var existente = await _transferenciaDA.ObtenerPorIdempotencyKeyAsync(idempotencyKey);
            if (existente != null)
                return (true, null, existente);

            var pre = await PreCheckAsync(clienteId, cuentaOrigen, cuentaDestino, monto);
            if (!pre.ok)
                return (false, pre.error, null);

            var transferencia = new Transferencia
            {
                ClienteId = clienteId,
                CuentaOrigen = cuentaOrigen,
                CuentaDestino = cuentaDestino,
                Monto = monto,
                Comision = monto * COMISION,
                FechaSolicitud = DateTime.Now,
                FechaEjecucion = DateTime.Now,
                Estado = monto > UMBRAL_ALTO_VALOR ? "PendienteAprobacion" : "Exitosa",
                EsProgramada = false,
                IdempotencyKey = idempotencyKey
            };

            try
            {
                var ejecutada = await _transferenciaDA.EjecutarTransferenciaAsync(transferencia);
                return (true, null, ejecutada);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        public async Task ProcesarProgramadasAsync()
        {
            var pendientes = await _transferenciaDA.ObtenerProgramadasPendientesAsync(DateTime.Now);

            foreach (var t in pendientes)
            {
                var result = await CrearTransferenciaAsync(
                    t.ClienteId, t.CuentaOrigen, t.CuentaDestino, t.Monto, t.IdempotencyKey);

                t.Estado = result.ok ? result.transferencia!.Estado : "Fallida";
                t.FechaEjecucion = DateTime.Now;
            }
        }
    }
}
