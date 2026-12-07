using api_escolar.DTOs.Materia;
using api_escolar.Enums;
using api_escolar.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api_escolar.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/materia")]
    public class MateriaController : ControllerBase
    {
        private readonly IMateriaService _materiaService;

        public MateriaController(IMateriaService materiaService)
        {
            _materiaService = materiaService;
        }

        private bool TryObtenerUsuarioId(out int usuarioId)
        {
            return int.TryParse(
                User.FindFirst("sub")?.Value, out usuarioId)
                && usuarioId > 0;
        }

        [HttpGet]
        public async Task<ActionResult<List<MateriaRespuestaDto>>> ObtenerTodas()
        {
            if (!TryObtenerUsuarioId(out var usuarioId))
                return Unauthorized();

            var materias = await _materiaService.ObtenerTodasAsync(usuarioId);

            return Ok(materias);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<MateriaRespuestaDto>> ObtenerPorId(int id)
        {
            if (!TryObtenerUsuarioId(out var usuarioId))
                return Unauthorized();

            var materia = await _materiaService.ObtenerPorIdAsync(id, usuarioId);

            if (materia is null)
                return NotFound(new { mensaje = "Materia no encontrada." });

            return Ok(materia);
        }

        [HttpPost]
        public async Task<ActionResult<MateriaRespuestaDto>> Crear(
            [FromBody] CrearMateriaDto dto)
        {
            if (!TryObtenerUsuarioId(out var usuarioId))
                return Unauthorized();

            var materia = await _materiaService.CrearAsync(dto, usuarioId);

            return CreatedAtAction(
                nameof(ObtenerPorId),
                new { id = materia.Id },
                materia);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Actualizar(
            int id, [FromBody] ActualizarMateriaDto dto)
        {
            if (!TryObtenerUsuarioId(out var usuarioId))
                return Unauthorized();

            var actualizada = await _materiaService.ActualizarAsync(
                id, dto, usuarioId);

            if (!actualizada)
                return NotFound(new { mensaje = "Materia no encontrada." });

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            if (!TryObtenerUsuarioId(out var usuarioId))
                return Unauthorized();

            var resultado = await _materiaService.EliminarAsync(id, usuarioId);

            return resultado switch
            {
                ResultadoEliminarMateria.Eliminada => NoContent(),

                ResultadoEliminarMateria.NoEncontrada =>
                    NotFound(new { mensaje = "Materia no encontrada." }),

                ResultadoEliminarMateria.TieneTareas =>
                    Conflict(new
                    {
                        mensaje = "Primero elimina las tareas de esta materia."
                    }),

                _ => StatusCode(StatusCodes.Status500InternalServerError)
            };
        }
    }
}
