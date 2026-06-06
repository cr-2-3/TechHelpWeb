// ============================================================
// Controllers/UsuariosController.cs
// Administración de usuarios del sistema (solo Administrador).
// Implementado con MVC + Razor, SIN API RESTful.
// ============================================================

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TechHelpWeb.Data;
using TechHelpWeb.Models;

namespace TechHelpWeb.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly AppDbContext _db;
        public UsuariosController(AppDbContext db) => _db = db;

        // Verifica sesión y rol de administrador
        private IActionResult? VerificarAdmin()
        {
            if (HttpContext.Session.GetInt32("UsuarioId") == null)
                return RedirectToAction("Login", "Auth");
            if (HttpContext.Session.GetString("RolUsuario") != "Administrador")
                return RedirectToAction("Index", "Solicitudes");
            return null;
        }

        // Carga la lista de roles para los dropdowns
        private async Task CargarRoles()
        {
            var roles = await _db.Roles.ToListAsync();
            ViewBag.Roles = new SelectList(roles, "RolId", "Nombre");
        }

        // GET /Usuarios — Lista todos los usuarios
        public async Task<IActionResult> Index()
        {
            var guard = VerificarAdmin();
            if (guard != null) return guard;

            var usuarios = await _db.Usuarios
                .Include(u => u.Rol)
                .OrderBy(u => u.NombreCompleto)
                .ToListAsync();
            return View(usuarios);
        }

        // GET /Usuarios/Crear — Formulario para nuevo usuario
        public async Task<IActionResult> Crear()
        {
            var guard = VerificarAdmin();
            if (guard != null) return guard;
            await CargarRoles();
            return View(new UsuarioAdminViewModel());
        }

        // POST /Usuarios/Crear — Registra un nuevo usuario en el sistema
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(UsuarioAdminViewModel model)
        {
            var guard = VerificarAdmin();
            if (guard != null) return guard;

            // Contraseña obligatoria al crear
            if (string.IsNullOrWhiteSpace(model.Password))
                ModelState.AddModelError("Password", "La contraseña es obligatoria al crear un usuario.");

            if (!ModelState.IsValid) { await CargarRoles(); return View(model); }

            // Verificar unicidad del correo
            if (await _db.Usuarios.AnyAsync(u => u.Correo == model.Correo))
            {
                ModelState.AddModelError("Correo", "Ese correo ya está registrado.");
                await CargarRoles();
                return View(model);
            }

            var usuario = new Usuario
            {
                NombreCompleto = model.NombreCompleto,
                Correo = model.Correo,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password!),
                RolId = model.RolId,
                Activo = model.Activo
            };

            _db.Usuarios.Add(usuario);
            await _db.SaveChangesAsync();
            TempData["Exito"] = "Usuario creado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        // GET /Usuarios/Editar/{id} — Formulario de edición
        public async Task<IActionResult> Editar(int id)
        {
            var guard = VerificarAdmin();
            if (guard != null) return guard;

            var usuario = await _db.Usuarios.FindAsync(id);
            if (usuario == null) return NotFound();

            await CargarRoles();
            var vm = new UsuarioAdminViewModel
            {
                UsuarioId = usuario.UsuarioId,
                NombreCompleto = usuario.NombreCompleto,
                Correo = usuario.Correo,
                RolId = usuario.RolId,
                Activo = usuario.Activo
            };
            return View(vm);
        }

        // POST /Usuarios/Editar/{id} — Actualiza datos del usuario
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, UsuarioAdminViewModel model)
        {
            var guard = VerificarAdmin();
            if (guard != null) return guard;

            if (!ModelState.IsValid) { await CargarRoles(); return View(model); }

            var usuario = await _db.Usuarios.FindAsync(id);
            if (usuario == null) return NotFound();

            usuario.NombreCompleto = model.NombreCompleto;
            usuario.Correo = model.Correo;
            usuario.RolId = model.RolId;
            usuario.Activo = model.Activo;

            // Solo actualizar contraseña si se proporciona una nueva
            if (!string.IsNullOrWhiteSpace(model.Password))
                usuario.PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password);

            await _db.SaveChangesAsync();
            TempData["Exito"] = "Usuario actualizado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        // POST /Usuarios/Eliminar/{id} — Elimina un usuario (no puede eliminar su propia cuenta)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            var guard = VerificarAdmin();
            if (guard != null) return guard;

            int uidActual = HttpContext.Session.GetInt32("UsuarioId")!.Value;
            if (id == uidActual)
            {
                TempData["Error"] = "No puedes eliminar tu propia cuenta.";
                return RedirectToAction(nameof(Index));
            }

            var usuario = await _db.Usuarios.FindAsync(id);
            if (usuario != null)
            {
                _db.Usuarios.Remove(usuario);
                await _db.SaveChangesAsync();
                TempData["Exito"] = "Usuario eliminado.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
