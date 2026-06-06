// ============================================================
// Controllers/AuthController.cs
// Maneja el login y cierre de sesión mediante MVC + Razor.
// NO usa API RESTful. Implementación directa con sesión HTTP.
// ============================================================

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechHelpWeb.Data;
using TechHelpWeb.Models;

namespace TechHelpWeb.Controllers
{
    public class AuthController : Controller
    {
        private readonly AppDbContext _db;

        // Inyección de dependencia del contexto EF Core
        public AuthController(AppDbContext db) => _db = db;

        // GET /Auth/Login — Muestra el formulario de inicio de sesión
        [HttpGet]
        public IActionResult Login()
        {
            // Si ya hay sesión activa, redirigir al módulo principal
            if (HttpContext.Session.GetInt32("UsuarioId") != null)
                return RedirectToAction("Index", "Solicitudes");
            return View();
        }

        // POST /Auth/Login — Valida credenciales y crea la sesión
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            // Buscar usuario activo por correo, incluyendo datos del rol
            var usuario = await _db.Usuarios
                .Include(u => u.Rol)
                .FirstOrDefaultAsync(u => u.Correo == model.Correo && u.Activo);

            // Verificar contraseña con BCrypt (hash almacenado en BD)
            if (usuario == null || !BCrypt.Net.BCrypt.Verify(model.Password, usuario.PasswordHash))
            {
                ModelState.AddModelError(string.Empty, "Correo o contraseña incorrectos.");
                return View(model);
            }

            // Guardar datos de sesión para uso en toda la aplicación
            HttpContext.Session.SetInt32("UsuarioId", usuario.UsuarioId);
            HttpContext.Session.SetString("NombreUsuario", usuario.NombreCompleto);
            HttpContext.Session.SetString("RolUsuario", usuario.Rol?.Nombre ?? "Usuario");
            HttpContext.Session.SetString("CorreoUsuario", usuario.Correo);

            return RedirectToAction("Index", "Solicitudes");
        }

        // GET /Auth/Logout — Cierra la sesión activa
        public IActionResult Logout()
        {
            HttpContext.Session.Clear(); // Eliminar todos los datos de sesión
            return RedirectToAction("Login");
        }
    }
}
