namespace BancoEnLinea.BC.Modelos
{
    public enum TipoCuenta
    {
        Ahorros = 1,
        Corriente = 2,
        Inversion = 3,
        PlazoFijo = 4
    }

    public enum Moneda
    {
        CRC = 1,
        USD = 2
    }

    public enum EstadoCuenta
    {
        Activa = 1,
        Bloqueada = 2,
        Cerrada = 3
    }

    public class Cuenta
    {
        public int Id { get; set; }

        public string NumeroCuenta { get; set; }   // 12 dígitos, único
        public TipoCuenta Tipo { get; set; }
        public Moneda Moneda { get; set; }
        public EstadoCuenta Estado { get; set; }

        public decimal Saldo { get; set; }

        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; }
    }
}
