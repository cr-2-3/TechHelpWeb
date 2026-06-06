// ============================================================
// Models/Entities.cs
// Contiene todas las entidades del dominio de TechHelpWeb.
// Cada clase representa una tabla en la base de datos relacional.
// ============================================================

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechHelpWeb.Models
{
    // ----------------------------------------------------------
    // Rol: define los perfiles de acceso del sistema.
    // Roles posibles: Administrador, Soporte, Usuario.
    // ----------------------------------------------------------
    public class Rol
    {
        [Key]
        public int RolId { get; set; }

        [Required, MaxLength(50)]
        public string Nombre { get; set; } = string.Empty;

        // Relación 1:N con Usuarios
        public ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
    }

    // ----------------------------------------------------------
    // Usuario: almacena credenciales y datos personales.
    // Relacionado con Rol mediante FK RolId.
    // ----------------------------------------------------------
    public class Usuario
    {
        [Key]
        public int UsuarioId { get; set; }

        [Required, MaxLength(100)]
        public string NombreCompleto { get; set; } = string.Empty;

        [Required, MaxLength(100), EmailAddress]
        public string Correo { get; set; } = string.Empty;

        // Contraseña almacenada como hash BCrypt (nunca en texto plano)
        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        // Estado activo/inactivo del usuario
        public bool Activo { get; set; } = true;

        // FK hacia la tabla Roles
        [ForeignKey(nameof(Rol))]
        public int RolId { get; set; }
        public Rol? Rol { get; set; }

        // Relación 1:N con SolicitudesSoporte
        public ICollection<SolicitudSoporte> Solicitudes { get; set; } = new List<SolicitudSoporte>();
    }

    // ----------------------------------------------------------
    // AreaSolicitante: catálogo de áreas de la institución.
    // Administración, Docencia, Laboratorio, etc.
    // ----------------------------------------------------------
    public class AreaSolicitante
    {
        [Key]
        public int AreaId { get; set; }

        [Required, MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        public ICollection<SolicitudSoporte> Solicitudes { get; set; } = new List<SolicitudSoporte>();
    }

    // ----------------------------------------------------------
    // TipoProblema: catálogo de tipos de incidente reportable.
    // Computador, Internet, Software, Impresora, etc.
    // ----------------------------------------------------------
    public class TipoProblema
    {
        [Key]
        public int TipoProblemaId { get; set; }

        [Required, MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        public ICollection<SolicitudSoporte> Solicitudes { get; set; } = new List<SolicitudSoporte>();
    }

    // ----------------------------------------------------------
    // Prioridad: catálogo de niveles de urgencia.
    // Baja, Media, Alta.
    // ----------------------------------------------------------
    public class Prioridad
    {
        [Key]
        public int PrioridadId { get; set; }

        [Required, MaxLength(50)]
        public string Nombre { get; set; } = string.Empty;

        public ICollection<SolicitudSoporte> Solicitudes { get; set; } = new List<SolicitudSoporte>();
    }

    // ----------------------------------------------------------
    // EstadoSolicitud: catálogo de estados del ticket.
    // Pendiente, En proceso, Resuelto.
    // ----------------------------------------------------------
    public class EstadoSolicitud
    {
        [Key]
        public int EstadoId { get; set; }

        [Required, MaxLength(50)]
        public string Nombre { get; set; } = string.Empty;

        public ICollection<SolicitudSoporte> Solicitudes { get; set; } = new List<SolicitudSoporte>();
    }

    // ----------------------------------------------------------
    // SolicitudSoporte: entidad principal del sistema.
    // Almacena cada ticket de soporte registrado por un usuario.
    // Relacionada con: Usuarios, AreasSolicitantes,
    // TiposProblema, Prioridades, EstadosSolicitud.
    // ----------------------------------------------------------
    public class SolicitudSoporte
    {
        [Key]
        public int SolicitudId { get; set; }

        [Required, MaxLength(100)]
        public string NombreCompleto { get; set; } = string.Empty;

        [Required, EmailAddress, MaxLength(100)]
        public string Correo { get; set; } = string.Empty;

        // FK hacia AreasSolicitantes
        [ForeignKey(nameof(Area))]
        public int AreaId { get; set; }
        public AreaSolicitante? Area { get; set; }

        // FK hacia TiposProblema
        [ForeignKey(nameof(TipoProblema))]
        public int TipoProblemaId { get; set; }
        public TipoProblema? TipoProblema { get; set; }

        // Descripción del problema (mínimo 10 caracteres según requerimiento)
        [Required, MinLength(10)]
        public string Descripcion { get; set; } = string.Empty;

        // FK hacia Prioridades
        [ForeignKey(nameof(Prioridad))]
        public int PrioridadId { get; set; }
        public Prioridad? Prioridad { get; set; }

        // Fecha de registro del ticket
        [Required]
        public DateTime FechaSolicitud { get; set; } = DateTime.Now;

        // FK hacia EstadosSolicitud (por defecto: Pendiente)
        [ForeignKey(nameof(Estado))]
        public int EstadoId { get; set; }
        public EstadoSolicitud? Estado { get; set; }

        // FK hacia Usuarios (usuario que registró la solicitud)
        [ForeignKey(nameof(Usuario))]
        public int UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }
    }
}
