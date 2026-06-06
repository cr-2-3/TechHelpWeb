// ============================================================
// Controllers/SolicitudesController.cs
// Vista Razor para registrar y visualizar solicitudes de soporte.
// Consume la API RESTful interna (SolicitudesApiController)
// mediante HttpClient para aplicar el patrón correcto.
// ============================================================

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Text.Json;
using TechHelpWeb.Data;
using TechHelpWeb.Models;

namespace TechHelpWeb.Controllers
{
    public class SolicitudesController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IHttpClientFactory _httpClientFactory;

        public SolicitudesController(AppDbContext db, IHttpClientFactory httpClientFactory)
        {
            _db = db;
            _httpClientFactory = httpClientFactory;
        }

        // Verifica sesión activa
        private IActionResult? VerificarSesion()
        {
            if (HttpContext.Session.GetInt32("UsuarioId") == null)
                return RedirectToAction("Login", "Auth");
            return null;
        }

        // Carga los catálogos para los dropdowns del formulario
        private async Task CargarCatalogos()
        {
            ViewBag.Areas = new SelectList(
                await _db.AreasSolicitantes.OrderBy(a => a.Nombre).ToListAsync(),
                "AreaId", "Nombre");
            ViewBag.Tipos = new SelectList(
                await _db.TiposProblema.OrderBy(t => t.Nombre).ToListAsync(),
                "TipoProblemaId", "Nombre");
            ViewBag.Prioridades = new SelectList(
                await _db.Prioridades.ToListAsync(),
                "PrioridadId", "Nombre");
            ViewBag.Estados = new SelectList(
                await _db.EstadosSolicitud.ToListAsync(),
                "EstadoId", "Nombre");
        }

        // GET /Solicitudes — Lista todas las solicitudes y muestra formulario
        public async Task<IActionResult> Index()
        {
            var guard = VerificarSesion();
            if (guard != null) return guard;

            await CargarCatalogos();

            // Pre-autocompletar el formulario con datos del perfil del usuario
            int uid = HttpContext.Session.GetInt32("UsuarioId")!.Value;
            var vm = new SolicitudViewModel
            {
                NombreCompleto = HttpContext.Session.GetString("NombreUsuario") ?? "",
                Correo = HttpContext.Session.GetString("CorreoUsuario") ?? "",
                FechaSolicitud = DateTime.Today
            };

            // Obtener lista de solicitudes vía API interna
            var solicitudes = await ObtenerSolicitudesDesdeApi();
            ViewBag.Solicitudes = solicitudes;

            return View(vm);
        }

        // POST /Solicitudes/Registrar — Envía nueva solicitud a la API
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registrar(SolicitudViewModel model)
        {
            var guard = VerificarSesion();
            if (guard != null) return guard;

            if (!ModelState.IsValid)
            {
                await CargarCatalogos();
                ViewBag.Solicitudes = await ObtenerSolicitudesDesdeApi();
                return View("Index", model);
            }

            int uid = HttpContext.Session.GetInt32("UsuarioId")!.Value;

            // Construir el DTO para enviar a la API
            var dto = new SolicitudCreateDto
            {
                NombreCompleto = model.NombreCompleto,
                Correo = model.Correo,
                AreaId = model.AreaId,
                TipoProblemaId = model.TipoProblemaId,
                Descripcion = model.Descripcion,
                PrioridadId = model.PrioridadId,
                FechaSolicitud = model.FechaSolicitud,
                EstadoId = 1, // Estado inicial siempre: Pendiente
                UsuarioId = uid
            };

            // Llamada a la API RESTful interna
            var client = _httpClientFactory.CreateClient("ApiInterna");
            var json = JsonSerializer.Serialize(dto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await client.PostAsync("/api/solicitudes", content);

            if (response.IsSuccessStatusCode)
                TempData["Exito"] = "Solicitud registrada correctamente.";
            else
                TempData["Error"] = "Error al registrar la solicitud. Intente nuevamente.";

            return RedirectToAction(nameof(Index));
        }

        // GET /Solicitudes/Editar/{id} — Formulario de edición
        public async Task<IActionResult> Editar(int id)
        {
            var guard = VerificarSesion();
            if (guard != null) return guard;

            var sol = await _db.SolicitudesSoporte.FindAsync(id);
            if (sol == null) return NotFound();

            await CargarCatalogos();
            var vm = new SolicitudViewModel
            {
                NombreCompleto = sol.NombreCompleto,
                Correo = sol.Correo,
                AreaId = sol.AreaId,
                TipoProblemaId = sol.TipoProblemaId,
                Descripcion = sol.Descripcion,
                PrioridadId = sol.PrioridadId,
                FechaSolicitud = sol.FechaSolicitud,
                EstadoId = sol.EstadoId
            };
            ViewBag.SolicitudId = id;
            return View(vm);
        }

        // POST /Solicitudes/Editar/{id} — Actualiza la solicitud completa
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, SolicitudViewModel model)
        {
            var guard = VerificarSesion();
            if (guard != null) return guard;

            if (!ModelState.IsValid)
            {
                await CargarCatalogos();
                ViewBag.SolicitudId = id;
                return View(model);
            }

            var sol = await _db.SolicitudesSoporte.FindAsync(id);
            if (sol == null) return NotFound();

            sol.NombreCompleto = model.NombreCompleto;
            sol.Correo = model.Correo;
            sol.AreaId = model.AreaId;
            sol.TipoProblemaId = model.TipoProblemaId;
            sol.Descripcion = model.Descripcion;
            sol.PrioridadId = model.PrioridadId;
            sol.FechaSolicitud = model.FechaSolicitud;
            sol.EstadoId = model.EstadoId;

            await _db.SaveChangesAsync();
            TempData["Exito"] = "Solicitud actualizada correctamente.";
            return RedirectToAction(nameof(Index));
        }

        // POST /Solicitudes/Eliminar/{id} — Elimina via API
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            var guard = VerificarSesion();
            if (guard != null) return guard;

            var client = _httpClientFactory.CreateClient("ApiInterna");
            await client.DeleteAsync($"/api/solicitudes/{id}");

            TempData["Exito"] = "Solicitud eliminada.";
            return RedirectToAction(nameof(Index));
        }

        // Helper: obtiene lista de solicitudes desde la API interna
        private async Task<List<SolicitudDto>> ObtenerSolicitudesDesdeApi()
        {
            try
            {
                var client = _httpClientFactory.CreateClient("ApiInterna");
                var response = await client.GetAsync("/api/solicitudes");
                if (!response.IsSuccessStatusCode) return new List<SolicitudDto>();

                var json = await response.Content.ReadAsStringAsync();
                var opts = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                return JsonSerializer.Deserialize<List<SolicitudDto>>(json, opts)
                       ?? new List<SolicitudDto>();
            }
            catch
            {
                return new List<SolicitudDto>();
            }
        }
    }
}
