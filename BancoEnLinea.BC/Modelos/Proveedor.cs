namespace BancoEnLinea.BC.Modelos
{
    public class Proveedor
    {
        public int Id { get; set; }
        public string Nombre { get; set; } 

        // Reglas para validar número de contrato obligatorio
        public int MinContrato { get; set; }
        public int MaxContrato { get; set; }
    }
}
