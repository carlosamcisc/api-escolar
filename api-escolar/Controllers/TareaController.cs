using System.ComponentModel.DataAnnotations;
using api_escolar.DTOs.Tarea;
using api_escolar.Enums;
using api_escolar.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api_escolar.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/tarea")]
    public class TareaController : ControllerBase
    {
        private readonly ITareaService _tareaService;

        public TareaController(ITareaService tareaService)
        {
            _tareaService = tareaService;
        }

        private bool TryObtenerUsuarioId(out int usuarioId)
        {
            return int.TryParse(
                User.FindFirst("sub")?.Value, out usuarioId)
                && usuarioId > 0;
        }

        [HttpGet]
        public async Task<ActionResult<List<TareaRespuestaDto>>> ObtenerTodas(
            [FromQuery, Range(1, int.MaxValue)] int? materiaId = null,
            [FromQuery, EnumDataType(typeof(EstadoTarea))]
        EstadoTarea? estado = null)
        {
            if (!TryObtenerUsuarioId(out var usuarioId))
                return Unauthorized();

            var tareas = await _tareaService.ObtenerTodasAsync(
                usuarioId, materiaId, estado);

            return Ok(tareas);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<TareaRespuestaDto>> ObtenerPorId(int id)
        {
            if (!TryObtenerUsuarioId(out var usuarioId))
                return Unauthorized();

            var tarea = await _tareaService.ObtenerPorIdAsync(id, usuarioId);

            if (tarea is null)
                return NotFound(new { mensaje = "Tarea no encontrada." });

            return Ok(tarea);
        }

        [HttpPost]
        public async Task<ActionResult<TareaRespuestaDto>> Crear(
            [FromBody] CrearTareaDto dto)
        {
            if (!TryObtenerUsuarioId(out var usuarioId))
                return Unauthorized();

            var tarea = await _tareaService.CrearAsync(dto, usuarioId);

            if (tarea is null)
            {
                return NotFound(new
                {
                    mensaje = "La materia no está disponible."
                });
            }

            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = tarea.Id },
                tarea);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Actualizar(
            int id, [FromBody] ActualizarTareaDto dto)
        {
            if (!TryObtenerUsuarioId(out var usuarioId))
                return Unauthorized();

            var resultado = await _tareaService.ActualizarAsync(
                id, dto, usuarioId);

            return resultado switch
            {
                ResultadoActualizarTarea.Actualizada => NoContent(),

                ResultadoActualizarTarea.NoEncontrada =>
                    NotFound(new { mensaje = "Tarea no encontrada." }),

                ResultadoActualizarTarea.MateriaNoDisponible =>
                    NotFound(new
                    {
                        mensaje = "La materia no está disponible."
                    }),

                _ => StatusCode(StatusCodes.Status500InternalServerError)
            };
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            if (!TryObtenerUsuarioId(out var usuarioId))
                return Unauthorized();

            var eliminada = await _tareaService.EliminarAsync(id, usuarioId);

            if (!eliminada)
                return NotFound(new { mensaje = "Tarea no encontrada." });

            return NoContent();
        }

    }
}
