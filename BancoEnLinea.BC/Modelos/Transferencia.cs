using System;

namespace BancoEnLinea.BC.Modelos
{
    public class Transferencia
    {
        public int Id { get; set; }

        public string CuentaOrigen { get; set; }
        public string CuentaDestino { get; set; } 

        public decimal Monto { get; set; }
        public decimal Comision { get; set; }

        public DateTime FechaSolicitud { get; set; }
        public DateTime? FechaEjecucion { get; set; }

        /// PendienteAprobacion, Exitosa, Fallida, Programada, Cancelada, Rechazada
        public string Estado { get; set; } = "Pendiente";

        public string IdempotencyKey { get; set; } 

        public bool EsProgramada { get; set; }
        public DateTime? FechaProgramada { get; set; }

        // para auditoría/filtros:
        public int ClienteId { get; set; }
    }
}
