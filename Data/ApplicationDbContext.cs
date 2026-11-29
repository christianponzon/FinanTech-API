using Microsoft.EntityFrameworkCore;
using FinanTech.Api.Models;

namespace FinanTech.Api.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Rol> Roles { get; set; }
    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<TipoPrestamo> TiposPrestamo { get; set; }
    public DbSet<Prestamo> Prestamos { get; set; }
    public DbSet<Cuota> Cuotas { get; set; }
    public DbSet<Pago> Pagos { get; set; }
    public DbSet<Notificacion> Notificaciones { get; set; }
    public DbSet<RecordatorioCuota> RecordatoriosCuota { get; set; }
    public DbSet<RecuperacionPassword> RecuperacionesPassword { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Roles
        modelBuilder.Entity<Rol>(entity =>
        {
            entity.Property(r => r.Nombre)
                .IsRequired()
                .HasMaxLength(30);

            entity.HasIndex(r => r.Nombre)
                .IsUnique();

            entity.HasData(
                new Rol { Id = 1, Nombre = "Administrador" },
                new Rol { Id = 2, Nombre = "Cliente" }
            );
        });

        // Usuarios
        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.Property(u => u.Nombres)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(u => u.Apellidos)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(u => u.Dni)
                .IsRequired()
                .HasMaxLength(8);

            entity.Property(u => u.Correo)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(u => u.PasswordHash)
                .IsRequired()
                .HasMaxLength(255);

            entity.Property(u => u.Telefono)
                .HasMaxLength(20);

            entity.HasIndex(u => u.Correo).IsUnique();
            entity.HasIndex(u => u.Dni).IsUnique();

            entity.HasOne(u => u.Rol)
                .WithMany(r => r.Usuarios)
                .HasForeignKey(u => u.RolId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Tipos de préstamos
        modelBuilder.Entity<TipoPrestamo>(entity =>
        {
            entity.Property(t => t.Nombre)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(t => t.Descripcion)
                .HasMaxLength(500);

            entity.Property(t => t.TasaInteresAnual)
                .HasPrecision(8, 4);

            entity.Property(t => t.MontoMinimo)
                .HasPrecision(18, 2);

            entity.Property(t => t.MontoMaximo)
                .HasPrecision(18, 2);
        });

        // Préstamos
        modelBuilder.Entity<Prestamo>(entity =>
        {
            entity.Property(p => p.MontoSolicitado)
                .HasPrecision(18, 2);

            entity.Property(p => p.TasaInteresAnual)
                .HasPrecision(8, 4);

            entity.Property(p => p.MontoTotal)
                .HasPrecision(18, 2);

            entity.Property(p => p.SaldoPendiente)
                .HasPrecision(18, 2);

            entity.Property(p => p.Estado)
                .HasMaxLength(30);

            entity.Property(p => p.Motivo)
                .HasMaxLength(500);

            entity.Property(p => p.Observaciones)
                .HasMaxLength(500);

            entity.HasOne(p => p.Usuario)
                .WithMany(u => u.Prestamos)
                .HasForeignKey(p => p.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(p => p.TipoPrestamo)
                .WithMany(t => t.Prestamos)
                .HasForeignKey(p => p.TipoPrestamoId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Cuotas
        modelBuilder.Entity<Cuota>(entity =>
        {
            entity.Property(c => c.Monto)
                .HasPrecision(18, 2);

            entity.Property(c => c.MontoPagado)
                .HasPrecision(18, 2);

            entity.Property(c => c.Estado)
                .HasMaxLength(30);

            entity.HasIndex(c => new
            {
                c.PrestamoId,
                c.NumeroCuota
            }).IsUnique();

            entity.HasOne(c => c.Prestamo)
                .WithMany(p => p.Cuotas)
                .HasForeignKey(c => c.PrestamoId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Pagos
        modelBuilder.Entity<Pago>(entity =>
        {
            entity.Property(p => p.Monto)
                .HasPrecision(18, 2);

            entity.Property(p => p.MetodoPago)
                .HasMaxLength(50);

            entity.Property(p => p.CodigoOperacion)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(p => p.Estado)
                .HasMaxLength(30);

            entity.HasIndex(p => p.CodigoOperacion)
                .IsUnique();

            entity.HasOne(p => p.Cuota)
                .WithMany(c => c.Pagos)
                .HasForeignKey(p => p.CuotaId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Notificaciones
        modelBuilder.Entity<Notificacion>(entity =>
        {
            entity.Property(n => n.Titulo)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(n => n.Mensaje)
                .IsRequired()
                .HasMaxLength(500);

            entity.Property(n => n.Tipo)
                .HasMaxLength(50);

            entity.HasOne(n => n.Usuario)
                .WithMany(u => u.Notificaciones)
                .HasForeignKey(n => n.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Recuperación de contraseña
        modelBuilder.Entity<RecuperacionPassword>(entity =>
        {
            entity.Property(r => r.CodigoHash)
                .IsRequired()
                .HasMaxLength(255);

            entity.Property(r => r.FechaCreacion)
                .IsRequired();

            entity.Property(r => r.FechaExpiracion)
                .IsRequired();

            entity.HasIndex(r => r.UsuarioId);

            entity.HasOne(r => r.Usuario)
                .WithMany()
                .HasForeignKey(r => r.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Configuración de recordatorios de cuotas
        modelBuilder.Entity<RecordatorioCuota>(entity =>
        {
            entity.HasKey(r => r.Id);

            entity.Property(r => r.Tipo)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(r => r.FechaEnvio)
                .IsRequired();

            entity.HasIndex(r => new
        {
            r.CuotaId,
            r.Tipo
        }).IsUnique();

        entity.HasOne(r => r.Cuota)
        .WithMany()
        .HasForeignKey(r => r.CuotaId)
        .OnDelete(DeleteBehavior.Restrict);
        });
    }
}