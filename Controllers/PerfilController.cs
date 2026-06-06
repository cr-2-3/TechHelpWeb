// ============================================================
// Controllers/PerfilController.cs
// CRUD del perfil del usuario autenticado + cambio de contraseña.
// Implementado 100% con MVC y Razor — SIN API RESTful.
// ============================================================

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechHelpWeb.Data;
using TechHelpWeb.Models;

namespace TechHelpWeb.Controllers
{
    public class PerfilController : Controller
    {
        private readonly AppDbContext _db;
        public PerfilController(AppDbContext db) => _db = db;

        // Método auxiliar: verifica sesión activa, redirige a login si no hay
        private IActionResult? VerificarSesion()
        {
            if (HttpContext.Session.GetInt32("UsuarioId") == null)
                return RedirectToAction("Login", "Auth");
            return null;
        }

        // GET /Perfil/Index — Muestra datos del perfil del usuario logueado
        public async Task<IActionResult> Index()
        {
            var redir = VerificarSesion();
            if (redir != null) return redir;

            int uid = HttpContext.Session.GetInt32("UsuarioId")!.Value;
            var usuario = await _db.Usuarios
                .Include(u => u.Rol)
                .FirstOrDefaultAsync(u => u.UsuarioId == uid);

            if (usuario == null) return NotFound();

            // Mapear entidad → ViewModel para la vista
            var vm = new PerfilViewModel
            {
                UsuarioId = usuario.UsuarioId,
                NombreCompleto = usuario.NombreCompleto,
                Correo = usuario.Correo,
                NombreRol = usuario.Rol?.Nombre
            };
            return View(vm);
        }

        // POST /Perfil/Index — Actualiza datos básicos del perfil
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(PerfilViewModel model)
        {
            var redir = VerificarSesion();
            if (redir != null) return redir;

            if (!ModelState.IsValid) return View(model);

            int uid = HttpContext.Session.GetInt32("UsuarioId")!.Value;
            var usuario = await _db.Usuarios
                .Include(u => u.Rol)
                .FirstOrDefaultAsync(u => u.UsuarioId == uid);

            if (usuario == null) return NotFound();

            // Verificar que el correo nuevo no exista en otro usuario
            bool correoEnUso = await _db.Usuarios
                .AnyAsync(u => u.Correo == model.Correo && u.UsuarioId != uid);
            if (correoEnUso)
            {
                ModelState.AddModelError("Correo", "Ese correo ya está en uso por otro usuario.");
                model.NombreRol = usuario.Rol?.Nombre;
                return View(model);
            }

            // Actualizar campos editables
            usuario.NombreCompleto = model.NombreCompleto;
            usuario.Correo = model.Correo;
            await _db.SaveChangesAsync();

            // Actualizar sesión con el nuevo nombre
            HttpContext.Session.SetString("NombreUsuario", usuario.NombreCompleto);
            HttpContext.Session.SetString("CorreoUsuario", usuario.Correo);

            TempData["Exito"] = "Perfil actualizado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        // GET /Perfil/CambiarPassword — Formulario para cambio de contraseña
        public IActionResult CambiarPassword()
        {
            var redir = VerificarSesion();
            if (redir != null) return redir;
            return View(new CambioPasswordViewModel());
        }

        // POST /Perfil/CambiarPassword — Procesa el cambio de contraseña
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarPassword(CambioPasswordViewModel model)
        {
            var redir = VerificarSesion();
            if (redir != null) return redir;

            if (!ModelState.IsValid) return View(model);

            int uid = HttpContext.Session.GetInt32("UsuarioId")!.Value;
            var usuario = await _db.Usuarios.FindAsync(uid);

            if (usuario == null) return NotFound();

            // Verificar que la contraseña actual sea correcta
            if (!BCrypt.Net.BCrypt.Verify(model.PasswordActual, usuario.PasswordHash))
            {
                ModelState.AddModelError("PasswordActual", "La contraseña actual no es correcta.");
                return View(model);
            }

            // Hashear y guardar la nueva contraseña
            usuario.PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.NuevaPassword);
            await _db.SaveChangesAsync();

            TempData["Exito"] = "Contraseña actualizada correctamente.";
            return RedirectToAction(nameof(Index));
        }
    }
}
