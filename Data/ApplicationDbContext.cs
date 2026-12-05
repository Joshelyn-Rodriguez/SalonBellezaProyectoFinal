using Microsoft.EntityFrameworkCore;
using SalonBelleza.Models;

namespace SalonBelleza.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Servicio> Servicios { get; set; }
        public DbSet<Empleado> Empleados { get; set; }
        public DbSet<Cita> Citas { get; set; }
        public DbSet<Recordatorio> Recordatorios { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<MovimientoInventario> MovimientosInventario { get; set; }
        public DbSet<Venta> Ventas { get; set; }
        public DbSet<DetalleVenta> DetallesVenta { get; set; }
        public DbSet<Pago> Pagos { get; set; }
        public DbSet<Usuario> Usuarios { get; set; } = null!;
        public DbSet<Rol> Roles { get; set; } = null!;
        public DbSet<HistorialAcceso> HistorialAccesos { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Rol>(entidad =>
            {
                entidad.ToTable("Roles");

                entidad.HasKey(r => r.RolId);

                entidad.Property(r => r.Nombre)
                    .HasMaxLength(50)
                    .IsRequired();

                entidad.HasIndex(r => r.Nombre)
                    .IsUnique();

                entidad.HasData(
                    new Rol
                    {
                        RolId = Rol.Administrador,
                        Nombre = "Administrador"
                    },
                    new Rol
                    {
                        RolId = Rol.Recepcion,
                        Nombre = "Recepción"
                    },
                    new Rol
                    {
                        RolId = Rol.Colaborador,
                        Nombre = "Colaborador"
                    },
                    new Rol
                    {
                        RolId = Rol.Cliente,
                        Nombre = "Cliente"
                    });
            });

            modelBuilder.Entity<Usuario>(entidad =>
            {
                entidad.ToTable("Usuarios");

                entidad.HasKey(u => u.UsuarioId);

                entidad.Property(u => u.NombreUsuario)
                    .HasMaxLength(50)
                    .IsRequired();

                entidad.Property(u => u.Correo)
                    .HasMaxLength(100)
                    .IsRequired();

                entidad.Property(u => u.NombreCompleto)
                    .HasMaxLength(100)
                    .IsRequired();

                entidad.Property(u => u.PasswordHash)
                    .HasMaxLength(256)
                    .IsRequired();

                entidad.Property(u => u.PasswordSalt)
                    .HasMaxLength(256)
                    .IsRequired();

                entidad.HasIndex(u => u.NombreUsuario)
                    .IsUnique();

                entidad.HasIndex(u => u.Correo)
                    .IsUnique();

                entidad.HasOne(u => u.Rol)
                    .WithMany(r => r.Usuarios)
                    .HasForeignKey(u => u.RolId)
                    .OnDelete(DeleteBehavior.Restrict);

                entidad.HasOne(u => u.Cliente)
                    .WithMany()
                    .HasForeignKey(u => u.ClienteId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<HistorialAcceso>(entidad =>
            {
                entidad.ToTable("HistorialAccesos");

                entidad.HasKey(h => h.HistorialAccesoId);

                entidad.Property(h => h.NombreUsuarioIntentado)
                    .HasMaxLength(100)
                    .IsRequired();

                entidad.Property(h => h.Detalle)
                    .HasMaxLength(200)
                    .IsRequired();

                entidad.HasOne(h => h.Usuario)
                    .WithMany()
                    .HasForeignKey(h => h.UsuarioId)
                    .OnDelete(DeleteBehavior.SetNull);
            });
        }
    }
}