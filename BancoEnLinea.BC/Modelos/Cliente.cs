using System.Collections.Generic;

namespace BancoEnLinea.BC.Modelos
{
    public class Cliente
    {
        public int Id { get; set; }
        public string Identificacion { get; set; }   // única
        public string NombreCompleto { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }

        // Para saber si tiene usuario asociado
        public Usuario Usuario { get; set; }

        public ICollection<Cuenta> Cuentas { get; set; } = new List<Cuenta>();

        public ICollection<Tercero> Terceros { get; set; } = new List<Tercero>();

    }
}
