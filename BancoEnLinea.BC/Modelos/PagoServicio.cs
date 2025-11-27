using System;

namespace BancoEnLinea.BC.Modelos
{
    public class PagoServicio
    {
        public int Id { get; set; }

        public int ClienteId { get; set; }
        public int ProveedorId { get; set; }
        public string NumeroContrato { get; set; } = null;
        public string CuentaOrigen { get; set; } = null;

        public decimal Monto { get; set; }

        public bool EsProgramado { get; set; }
        public DateTime FechaSolicitud { get; set; }
        public DateTime? FechaEjecucion { get; set; }
        public DateTime? FechaProgramada { get; set; }

        public string Estado { get; set; } = "Pendiente";
        public string NumeroReferencia { get; set; }
        public string ArchivoComprobante { get; set; } // ruta del PDF
    }
}
