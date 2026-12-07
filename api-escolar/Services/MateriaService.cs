using api_escolar.Data;
using api_escolar.DTOs.Materia;
using api_escolar.Enums;
using api_escolar.Models;
using api_escolar.Services.Interfaces;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
namespace api_escolar.Services
{
public class MateriaService : IMateriaService
    {
        private readonly TareasEscolaresContext _context;

        public MateriaService(TareasEscolaresContext context)
        {
            _context = context;
        }

        private IQueryable<MateriaRespuestaDto> ConsultarMaterias(int usuarioId)
        {
            return _context.Set<Materia>()
                .AsNoTracking()
                .Where(m => m.UsuarioId == usuarioId)
                .Select(m => new MateriaRespuestaDto
                {
                    Id = m.Id,
                    Nombre = m.Nombre,
                    Profesor = m.Profesor,
                    Color = m.Color,
                    CantidadTareas = m.Tareas.Count()
                });
        }

        public async Task<List<MateriaRespuestaDto>> ObtenerTodasAsync(
            int usuarioId)
        {
            return await ConsultarMaterias(usuarioId)
                .OrderBy(m => m.Nombre)
                .ThenBy(m => m.Id)
                .ToListAsync();
        }

        public async Task<MateriaRespuestaDto?> ObtenerPorIdAsync(
            int id, int usuarioId)
        {
            return await ConsultarMaterias(usuarioId)
                .SingleOrDefaultAsync(m => m.Id == id);
        }

        public async Task<MateriaRespuestaDto> CrearAsync(
            CrearMateriaDto dto, int usuarioId)
        {
            var materia = new Materia
            {
                UsuarioId = usuarioId,
                Nombre = dto.Nombre.Trim(),
                Profesor = NormalizarOpcional(dto.Profesor),
                Color = NormalizarOpcional(dto.Color)?.ToUpperInvariant()
            };

            _context.Set<Materia>().Add(materia);
            await _context.SaveChangesAsync();

            return new MateriaRespuestaDto
            {
                Id = materia.Id,
                Nombre = materia.Nombre,
                Profesor = materia.Profesor,
                Color = materia.Color,
                CantidadTareas = 0
            };
        }

        public async Task<bool> ActualizarAsync(
            int id, ActualizarMateriaDto dto, int usuarioId)
        {
            var materia = await _context.Set<Materia>()
                .SingleOrDefaultAsync(
                    m => m.Id == id && m.UsuarioId == usuarioId);

            if (materia is null)
                return false;

            materia.Nombre = dto.Nombre.Trim();
            materia.Profesor = NormalizarOpcional(dto.Profesor);
            materia.Color = NormalizarOpcional(dto.Color)?.ToUpperInvariant();

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                // Otra solicitud pudo eliminar la materia.
                return false;
            }

            return true;
        }

        public async Task<ResultadoEliminarMateria> EliminarAsync(
            int id, int usuarioId)
        {
            var materia = await _context.Set<Materia>()
                .SingleOrDefaultAsync(
                    m => m.Id == id && m.UsuarioId == usuarioId);

            if (materia is null)
                return ResultadoEliminarMateria.NoEncontrada;

            var tieneTareas = await _context.Set<Tarea>()
                .AnyAsync(t => t.MateriaId == id);

            if (tieneTareas)
                return ResultadoEliminarMateria.TieneTareas;

            _context.Set<Materia>().Remove(materia);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                return ResultadoEliminarMateria.NoEncontrada;
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is SqlException { Number: 547 })
            {
                // La FK protege si se agregó una tarea entre
                // la comprobación anterior y la eliminación.
                _context.Entry(materia).State = EntityState.Unchanged;
                return ResultadoEliminarMateria.TieneTareas;
            }

            return ResultadoEliminarMateria.Eliminada;
        }

        private static string? NormalizarOpcional(string? valor)
        {
            return string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
        }

    }
}
