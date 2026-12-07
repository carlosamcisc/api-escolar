using api_escolar.DTOs.Tarea;
using api_escolar.Enums;
namespace api_escolar.Services.Interfaces
{
    public interface ITareaService
    {
        Task<List<TareaRespuestaDto>> ObtenerTodasAsync(
       int usuarioId,
       int? materiaId = null,
       EstadoTarea? estado = null);

        Task<TareaRespuestaDto?> ObtenerPorIdAsync(int id, int usuarioId);

        Task<TareaRespuestaDto?> CrearAsync(
            CrearTareaDto dto, int usuarioId);

        Task<ResultadoActualizarTarea> ActualizarAsync(
            int id, ActualizarTareaDto dto, int usuarioId);

        Task<bool> EliminarAsync(int id, int usuarioId);
    }
}
