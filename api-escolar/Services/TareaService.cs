using api_escolar.Data;
using api_escolar.DTOs.Tarea;
using api_escolar.Enums;
using api_escolar.Models;
using api_escolar.Services.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
namespace api_escolar.Services
{
    public class TareaService: ITareaService
    {
        private readonly TareasEscolaresContext _context;

        public TareaService(TareasEscolaresContext context)
        {
            _context = context;
        }

        public async Task<List<TareaRespuestaDto>> ObtenerTodasAsync(
            int usuarioId,
            int? materiaId = null,
            EstadoTarea? estado = null)
        {
            var consulta = _context.Set<Tarea>()
                .AsNoTracking()
                .Where(t => t.Materia.UsuarioId == usuarioId);

            if (materiaId.HasValue)
            {
                consulta = consulta.Where(
                    t => t.MateriaId == materiaId.Value);
            }

            if (estado.HasValue)
            {
                var estadoByte = (byte)estado.Value;
                consulta = consulta.Where(t => t.Estado == estadoByte);
            }

            var tareas = await consulta
                .Include(t => t.Materia)
                .OrderBy(t => t.FechaEntrega)
                .ThenBy(t => t.Id)
                .ToListAsync();

            return tareas.Select(MapearRespuesta).ToList();
        }

        public async Task<TareaRespuestaDto?> ObtenerPorIdAsync(
            int id, int usuarioId)
        {
            var tarea = await _context.Set<Tarea>()
                .AsNoTracking()
                .Include(t => t.Materia)
                .SingleOrDefaultAsync(
                    t => t.Id == id && t.Materia.UsuarioId == usuarioId);

            return tarea is null ? null : MapearRespuesta(tarea);
        }

        public async Task<TareaRespuestaDto?> CrearAsync(
            CrearTareaDto dto, int usuarioId)
        {
            var materia = await _context.Set<Materia>()
                .SingleOrDefaultAsync(
                    m => m.Id == dto.MateriaId && m.UsuarioId == usuarioId);

            if (materia is null)
                return null;

            var tarea = new Tarea
            {
                MateriaId = materia.Id,
                Materia = materia,
                Titulo = dto.Titulo.Trim(),
                Descripcion = NormalizarOpcional(dto.Descripcion),
                FechaEntrega = dto.FechaEntrega!.Value.UtcDateTime,
                Estado = (byte)EstadoTarea.Pendiente,
                Prioridad = (byte)dto.Prioridad,
                FechaCreacion = DateTime.UtcNow
            };

            _context.Set<Tarea>().Add(tarea);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is SqlException { Number: 547 })
            {
                // La materia pudo eliminarse antes de guardar la tarea.
                _context.Entry(tarea).State = EntityState.Detached;
                return null;
            }

            return MapearRespuesta(tarea);
        }

        public async Task<ResultadoActualizarTarea> ActualizarAsync(
            int id, ActualizarTareaDto dto, int usuarioId)
        {
            var tarea = await _context.Set<Tarea>()
                .SingleOrDefaultAsync(
                    t => t.Id == id && t.Materia.UsuarioId == usuarioId);

            if (tarea is null)
                return ResultadoActualizarTarea.NoEncontrada;

            var materiaDisponible = await _context.Set<Materia>()
                .AnyAsync(
                    m => m.Id == dto.MateriaId && m.UsuarioId == usuarioId);

            if (!materiaDisponible)
                return ResultadoActualizarTarea.MateriaNoDisponible;

            tarea.MateriaId = dto.MateriaId;
            tarea.Titulo = dto.Titulo.Trim();
            tarea.Descripcion = NormalizarOpcional(dto.Descripcion);
            tarea.FechaEntrega = dto.FechaEntrega!.Value.UtcDateTime;
            tarea.Estado = (byte)dto.Estado!.Value;
            tarea.Prioridad = (byte)dto.Prioridad!.Value;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                return ResultadoActualizarTarea.NoEncontrada;
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is SqlException { Number: 547 })
            {
                _context.Entry(tarea).State = EntityState.Detached;
                return ResultadoActualizarTarea.MateriaNoDisponible;
            }

            return ResultadoActualizarTarea.Actualizada;
        }

        public async Task<bool> EliminarAsync(int id, int usuarioId)
        {
            var tarea = await _context.Set<Tarea>()
                .SingleOrDefaultAsync(
                    t => t.Id == id && t.Materia.UsuarioId == usuarioId);

            if (tarea is null)
                return false;

            _context.Set<Tarea>().Remove(tarea);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                return false;
            }

            return true;
        }

        private static TareaRespuestaDto MapearRespuesta(Tarea tarea)
        {
            return new TareaRespuestaDto
            {
                Id = tarea.Id,
                MateriaId = tarea.MateriaId,
                MateriaNombre = tarea.Materia.Nombre,
                Titulo = tarea.Titulo,
                Descripcion = tarea.Descripcion,

                FechaEntrega = new DateTimeOffset(
                    DateTime.SpecifyKind(
                        tarea.FechaEntrega, DateTimeKind.Utc)),

                Estado = (EstadoTarea)tarea.Estado,
                Prioridad = (PrioridadTarea)tarea.Prioridad,

                FechaCreacion = new DateTimeOffset(
                    DateTime.SpecifyKind(
                        tarea.FechaCreacion, DateTimeKind.Utc))
            };
        }

        private static string? NormalizarOpcional(string? valor)
        {
            return string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
        }
    }
}
