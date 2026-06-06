// ============================================================
// Controllers/SolicitudesApiController.cs
// API RESTful exclusiva para el CRUD de solicitudes de soporte.
// Rutas definidas según el requerimiento:
//   GET    /api/solicitudes          → listar todas
//   GET    /api/solicitudes/{id}     → buscar por ID
//   POST   /api/solicitudes          → registrar nueva
//   PUT    /api/solicitudes/{id}/estado → actualizar estado
//   DELETE /api/solicitudes/{id}     → eliminar
// ============================================================

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechHelpWeb.Data;
using TechHelpWeb.Models;

namespace TechHelpWeb.Controllers
{
    // [ApiController] habilita validación automática del modelo y
    // respuestas JSON sin necesidad de [FromBody] explícito
    [ApiController]
    [Route("api/solicitudes")]
    public class SolicitudesApiController : ControllerBase
    {
        private readonly AppDbContext _db;
        public SolicitudesApiController(AppDbContext db) => _db = db;

        // ── GET /api/solicitudes ─────────────────────────────────
        // Retorna todas las solicitudes con sus relaciones incluidas
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var solicitudes = await _db.SolicitudesSoporte
                .Include(s => s.Area)
                .Include(s => s.TipoProblema)
                .Include(s => s.Prioridad)
                .Include(s => s.Estado)
                .Include(s => s.Usuario)
                .OrderByDescending(s => s.FechaSolicitud)
                .Select(s => new SolicitudDto
                {
                    SolicitudId = s.SolicitudId,
                    NombreCompleto = s.NombreCompleto,
                    Correo = s.Correo,
                    Area = s.Area!.Nombre,
                    TipoProblema = s.TipoProblema!.Nombre,
                    Descripcion = s.Descripcion,
                    Prioridad = s.Prioridad!.Nombre,
                    FechaSolicitud = s.FechaSolicitud,
                    Estado = s.Estado!.Nombre,
                    UsuarioId = s.UsuarioId
                })
                .ToListAsync();

            return Ok(solicitudes);
        }

        // ── GET /api/solicitudes/{id} ────────────────────────────
        // Retorna una solicitud específica por su ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var solicitud = await _db.SolicitudesSoporte
                .Include(s => s.Area)
                .Include(s => s.TipoProblema)
                .Include(s => s.Prioridad)
                .Include(s => s.Estado)
                .Where(s => s.SolicitudId == id)
                .Select(s => new SolicitudDto
                {
                    SolicitudId = s.SolicitudId,
                    NombreCompleto = s.NombreCompleto,
                    Correo = s.Correo,
                    Area = s.Area!.Nombre,
                    TipoProblema = s.TipoProblema!.Nombre,
                    Descripcion = s.Descripcion,
                    Prioridad = s.Prioridad!.Nombre,
                    FechaSolicitud = s.FechaSolicitud,
                    Estado = s.Estado!.Nombre,
                    UsuarioId = s.UsuarioId
                })
                .FirstOrDefaultAsync();

            if (solicitud == null)
                return NotFound(new { mensaje = $"Solicitud con ID {id} no encontrada." });

            return Ok(solicitud);
        }

        // ── POST /api/solicitudes ────────────────────────────────
        // Registra una nueva solicitud de soporte
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] SolicitudCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var solicitud = new SolicitudSoporte
            {
                NombreCompleto = dto.NombreCompleto,
                Correo = dto.Correo,
                AreaId = dto.AreaId,
                TipoProblemaId = dto.TipoProblemaId,
                Descripcion = dto.Descripcion,
                PrioridadId = dto.PrioridadId,
                FechaSolicitud = dto.FechaSolicitud,
                EstadoId = dto.EstadoId == 0 ? 1 : dto.EstadoId, // Por defecto: Pendiente
                UsuarioId = dto.UsuarioId
            };

            _db.SolicitudesSoporte.Add(solicitud);
            await _db.SaveChangesAsync();

            // HTTP 201 Created con la URL del recurso creado
            return CreatedAtAction(nameof(GetById),
                new { id = solicitud.SolicitudId },
                new { solicitudId = solicitud.SolicitudId, mensaje = "Solicitud registrada." });
        }

        // ── PUT /api/solicitudes/{id}/estado ─────────────────────
        // Actualiza solo el estado de una solicitud existente
        [HttpPut("{id}/estado")]
        public async Task<IActionResult> UpdateEstado(int id, [FromBody] ActualizarEstadoDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var solicitud = await _db.SolicitudesSoporte.FindAsync(id);
            if (solicitud == null)
                return NotFound(new { mensaje = $"Solicitud {id} no encontrada." });

            // Verificar que el estado exista en el catálogo
            bool estadoValido = await _db.EstadosSolicitud.AnyAsync(e => e.EstadoId == dto.EstadoId);
            if (!estadoValido)
                return BadRequest(new { mensaje = "EstadoId no válido." });

            solicitud.EstadoId = dto.EstadoId;
            await _db.SaveChangesAsync();

            return Ok(new { mensaje = "Estado actualizado correctamente." });
        }

        // ── DELETE /api/solicitudes/{id} ─────────────────────────
        // Elimina permanentemente una solicitud
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var solicitud = await _db.SolicitudesSoporte.FindAsync(id);
            if (solicitud == null)
                return NotFound(new { mensaje = $"Solicitud {id} no encontrada." });

            _db.SolicitudesSoporte.Remove(solicitud);
            await _db.SaveChangesAsync();

            return Ok(new { mensaje = "Solicitud eliminada correctamente." });
        }
    }
}
