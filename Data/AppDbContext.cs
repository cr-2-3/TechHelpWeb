// ============================================================
// Data/AppDbContext.cs
// Contexto de Entity Framework Core.
// Define el mapeo ORM y los datos semilla (seed data).
// ============================================================

using Microsoft.EntityFrameworkCore;
using TechHelpWeb.Models;

namespace TechHelpWeb.Data
{
    public class AppDbContext : DbContext
    {
        // Constructor que recibe opciones de configuración (inyección de dependencias)
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // ── DbSets (tablas) ──────────────────────────────────────
        public DbSet<Rol> Roles => Set<Rol>();
        public DbSet<Usuario> Usuarios => Set<Usuario>();
        public DbSet<AreaSolicitante> AreasSolicitantes => Set<AreaSolicitante>();
        public DbSet<TipoProblema> TiposProblema => Set<TipoProblema>();
        public DbSet<Prioridad> Prioridades => Set<Prioridad>();
        public DbSet<EstadoSolicitud> EstadosSolicitud => Set<EstadoSolicitud>();
        public DbSet<SolicitudSoporte> SolicitudesSoporte => Set<SolicitudSoporte>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ── Índice único en correo de usuario ───────────────
            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.Correo)
                .IsUnique();

            // ── Seed data: Roles ─────────────────────────────────
            modelBuilder.Entity<Rol>().HasData(
                new Rol { RolId = 1, Nombre = "Administrador" },
                new Rol { RolId = 2, Nombre = "Soporte" },
                new Rol { RolId = 3, Nombre = "Usuario" }
            );

            // ── Seed data: Usuarios de prueba ────────────────────
            // Contraseñas hasheadas con BCrypt (no se almacenan en texto plano)
            // admin@techhelp.cl / Admin123*
            // soporte@techhelp.cl / Soporte123*
            // usuario@techhelp.cl / Usuario123*
            modelBuilder.Entity<Usuario>().HasData(
                new Usuario
                {
                    UsuarioId = 1,
                    NombreCompleto = "Administrador Sistema",
                    Correo = "admin@techhelp.cl",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123*"),
                    RolId = 1,
                    Activo = true
                },
                new Usuario
                {
                    UsuarioId = 2,
                    NombreCompleto = "Técnico Soporte",
                    Correo = "soporte@techhelp.cl",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Soporte123*"),
                    RolId = 2,
                    Activo = true
                },
                new Usuario
                {
                    UsuarioId = 3,
                    NombreCompleto = "Juan Pérez",
                    Correo = "usuario@techhelp.cl",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Usuario123*"),
                    RolId = 3,
                    Activo = true
                }
            );

            // ── Seed data: Áreas solicitantes ────────────────────
            modelBuilder.Entity<AreaSolicitante>().HasData(
                new AreaSolicitante { AreaId = 1, Nombre = "Administración" },
                new AreaSolicitante { AreaId = 2, Nombre = "Docencia" },
                new AreaSolicitante { AreaId = 3, Nombre = "Laboratorio" },
                new AreaSolicitante { AreaId = 4, Nombre = "Biblioteca" },
                new AreaSolicitante { AreaId = 5, Nombre = "Dirección" },
                new AreaSolicitante { AreaId = 6, Nombre = "Otro" }
            );

            // ── Seed data: Tipos de problema ─────────────────────
            modelBuilder.Entity<TipoProblema>().HasData(
                new TipoProblema { TipoProblemaId = 1, Nombre = "Problema con computador" },
                new TipoProblema { TipoProblemaId = 2, Nombre = "Problema con internet" },
                new TipoProblema { TipoProblemaId = 3, Nombre = "Problema con software" },
                new TipoProblema { TipoProblemaId = 4, Nombre = "Problema con impresora" },
                new TipoProblema { TipoProblemaId = 5, Nombre = "Problema con cuenta institucional" },
                new TipoProblema { TipoProblemaId = 6, Nombre = "Otro" }
            );

            // ── Seed data: Prioridades ────────────────────────────
            modelBuilder.Entity<Prioridad>().HasData(
                new Prioridad { PrioridadId = 1, Nombre = "Baja" },
                new Prioridad { PrioridadId = 2, Nombre = "Media" },
                new Prioridad { PrioridadId = 3, Nombre = "Alta" }
            );

            // ── Seed data: Estados de solicitud ──────────────────
            // El estado por defecto al crear una solicitud es Pendiente (EstadoId = 1)
            modelBuilder.Entity<EstadoSolicitud>().HasData(
                new EstadoSolicitud { EstadoId = 1, Nombre = "Pendiente" },
                new EstadoSolicitud { EstadoId = 2, Nombre = "En proceso" },
                new EstadoSolicitud { EstadoId = 3, Nombre = "Resuelto" }
            );
        }
    }
}
