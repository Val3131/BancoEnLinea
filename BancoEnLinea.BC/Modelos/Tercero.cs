namespace BancoEnLinea.BC.Modelos
{
    public class Tercero
    {
        public int Id { get; set; }

        public string Alias { get; set; }          // 3-30 caracteres, único por cliente
        public string Banco { get; set; }
        public Moneda Moneda { get; set; }
        public string NumeroCuenta { get; set; }   // 12-20 dígitos
        public string Pais { get; set; }

        public bool Activo { get; set; } = false;  // se puede usar para "confirmado"

        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; }
    }
}
