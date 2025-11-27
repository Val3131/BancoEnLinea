using BancoEnLinea.BC.Modelos;
using Microsoft.EntityFrameworkCore;

namespace BancoEnLinea.DA.Config
{
    public class BancoContext : DbContext
    {
        public BancoContext(DbContextOptions<BancoContext> options) : base(options) { }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Cuenta> Cuentas { get; set; }
        public DbSet<Tercero> Terceros { get; set; }
        public DbSet<Transferencia> Transferencias { get; set; } = null!;
        public DbSet<Proveedor> Proveedores { get; set; } = null!;
        public DbSet<PagoServicio> PagosServicios { get; set; } = null!;


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Usuario
            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.Correo)
                .IsUnique();

            modelBuilder.Entity<Usuario>()
                .Property(u => u.Correo)
                .IsRequired();

            // Cliente
            modelBuilder.Entity<Cliente>()
                .HasIndex(c => c.Identificacion)
                .IsUnique();

            modelBuilder.Entity<Cliente>()
                .Property(c => c.Identificacion)
                .IsRequired();

            modelBuilder.Entity<Cliente>()
                .Property(c => c.NombreCompleto)
                .IsRequired();

            modelBuilder.Entity<Cliente>()
                .Property(c => c.Correo)
                .IsRequired();

            // Relación 1-1 Cliente-Usuario
            modelBuilder.Entity<Cliente>()
                .HasOne(c => c.Usuario)
                .WithOne(u => u.Cliente)
                .HasForeignKey<Usuario>(u => u.ClienteId);

            modelBuilder.Entity<Cuenta>(entity =>
            {
                entity.Property(c => c.NumeroCuenta)
                    .IsRequired()
                    .HasMaxLength(20);

                entity.HasIndex(c => c.NumeroCuenta)
                    .IsUnique();

                entity.Property(c => c.Saldo)
                    .HasColumnType("decimal(18,2)");

                entity.HasOne(c => c.Cliente)
                    .WithMany(cl => cl.Cuentas)
                    .HasForeignKey(c => c.ClienteId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Tercero>(entity =>
            {
                entity.Property(t => t.Alias)
                    .IsRequired()
                    .HasMaxLength(30);

                entity.Property(t => t.Banco)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(t => t.NumeroCuenta)
                    .IsRequired()
                    .HasMaxLength(20);

                entity.Property(t => t.Pais)
                    .IsRequired()
                    .HasMaxLength(50);

                // Alias único por cliente
                entity.HasIndex(t => new { t.ClienteId, t.Alias })
                    .IsUnique();

                entity.HasOne(t => t.Cliente)
                    .WithMany(c => c.Terceros)
                    .HasForeignKey(t => t.ClienteId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
            modelBuilder.Entity<Transferencia>(entity =>
            {
                entity.ToTable("Transferencias");

                entity.Property(t => t.CuentaOrigen).HasMaxLength(20).IsRequired();
                entity.Property(t => t.CuentaDestino).HasMaxLength(20).IsRequired();
                entity.Property(t => t.Estado).HasMaxLength(30).IsRequired();
                entity.Property(t => t.IdempotencyKey).HasMaxLength(200).IsRequired();
            });
            modelBuilder.Entity<Proveedor>(entity =>
            {
                entity.Property(p => p.Nombre).HasMaxLength(100).IsRequired();
            });

            modelBuilder.Entity<PagoServicio>(entity =>
            {
                entity.Property(p => p.NumeroContrato).HasMaxLength(30).IsRequired();
                entity.Property(p => p.CuentaOrigen).HasMaxLength(20).IsRequired();
                entity.Property(p => p.Estado).HasMaxLength(20).IsRequired();
            });
        }
    }
}
