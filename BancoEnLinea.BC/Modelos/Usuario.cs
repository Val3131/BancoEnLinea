using System;

namespace BancoEnLinea.BC.Modelos
{
    public enum RolUsuario
    {
        Administrador,
        Gestor,
        Cliente
    }

    public class Usuario
    {
        public int Id { get; set; }
        public string Correo { get; set; }
        public string ContrasenaHash { get; set; }
        public RolUsuario Rol { get; set; }

        public int IntentosFallidos { get; set; }
        public DateTime? BloqueadoHasta { get; set; }

        // Relación 1-1 con Cliente cuando el rol es Cliente
        public int? ClienteId { get; set; }
        public Cliente Cliente { get; set; }
    }
}
