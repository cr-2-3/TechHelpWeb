// ============================================================
// Models/ViewModels.cs
// ViewModels para formularios MVC (Razor) y DTOs para la API.
// Separados de las entidades para no exponer datos sensibles.
// ============================================================

using System.ComponentModel.DataAnnotations;

namespace TechHelpWeb.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "El correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "Formato de correo inválido.")]
        public string Correo { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }

    public class PerfilViewModel
    {
        public int UsuarioId { get; set; }

        [Required(ErrorMessage = "El nombre completo es obligatorio.")]
        [MaxLength(100)]
        [Display(Name = "Nombre completo")]
        public string NombreCompleto { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "Formato de correo inválido.")]
        [MaxLength(100)]
        public string Correo { get; set; } = string.Empty;

        public string? NombreRol { get; set; }
    }

    public class CambioPasswordViewModel
    {
        [Required(ErrorMessage = "Ingrese su contraseña actual.")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña actual")]
        public string PasswordActual { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese la nueva contraseña.")]
        [MinLength(6, ErrorMessage = "Mínimo 6 caracteres.")]
        [DataType(DataType.Password)]
        [Display(Name = "Nueva contraseña")]
        public string NuevaPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Confirme la nueva contraseña.")]
        [Compare(nameof(NuevaPassword), ErrorMessage = "Las contraseñas no coinciden.")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirmar contraseña")]
        public string ConfirmarPassword { get; set; } = string.Empty;
    }

    public class UsuarioAdminViewModel
    {
        public int UsuarioId { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [Display(Name = "Nombre completo")]
        public string NombreCompleto { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "Formato inválido.")]
        public string Correo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Seleccione un rol.")]
        [Display(Name = "Rol")]
        public int RolId { get; set; }

        public bool Activo { get; set; } = true;

        [MinLength(6, ErrorMessage = "Mínimo 6 caracteres.")]
        [DataType(DataType.Password)]
        public string? Password { get; set; }
    }

    public class SolicitudViewModel
    {
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [Display(Name = "Nombre completo")]
        public string NombreCompleto { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "Formato de correo inválido.")]
        public string Correo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Seleccione un área.")]
        [Display(Name = "Área solicitante")]
        public int AreaId { get; set; }

        [Required(ErrorMessage = "Seleccione un tipo de problema.")]
        [Display(Name = "Tipo de problema")]
        public int TipoProblemaId { get; set; }

        [Required(ErrorMessage = "La descripción es obligatoria.")]
        [MinLength(10, ErrorMessage = "Mínimo 10 caracteres.")]
        public string Descripcion { get; set; } = string.Empty;

        [Required(ErrorMessage = "Seleccione una prioridad.")]
        public int PrioridadId { get; set; }

        [Required(ErrorMessage = "La fecha es obligatoria.")]
        [Display(Name = "Fecha de solicitud")]
        public DateTime FechaSolicitud { get; set; } = DateTime.Today;

        public int EstadoId { get; set; } = 1;
    }

    public class SolicitudDto
    {
        public int SolicitudId { get; set; }
        public string NombreCompleto { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string Area { get; set; } = string.Empty;
        public string TipoProblema { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public string Prioridad { get; set; } = string.Empty;
        public DateTime FechaSolicitud { get; set; }
        public string Estado { get; set; } = string.Empty;
        public int UsuarioId { get; set; }
    }

    public class ActualizarEstadoDto
    {
        [Required]
        public int EstadoId { get; set; }
    }

    public class SolicitudCreateDto
    {
        [Required]
        public string NombreCompleto { get; set; } = string.Empty;
        [Required, EmailAddress]
        public string Correo { get; set; } = string.Empty;
        [Required]
        public int AreaId { get; set; }
        [Required]
        public int TipoProblemaId { get; set; }
        [Required, MinLength(10)]
        public string Descripcion { get; set; } = string.Empty;
        [Required]
        public int PrioridadId { get; set; }
        [Required]
        public DateTime FechaSolicitud { get; set; }
        public int EstadoId { get; set; } = 1;
        public int UsuarioId { get; set; }
    }
}
