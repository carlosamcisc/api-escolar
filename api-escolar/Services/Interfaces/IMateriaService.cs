using api_escolar.DTOs.Materia;
using api_escolar.Enums;
namespace api_escolar.Services.Interfaces
{
    public interface IMateriaService
    {
        Task<List<MateriaRespuestaDto>> ObtenerTodasAsync(int usuarioId);

        Task<MateriaRespuestaDto?> ObtenerPorIdAsync(int id, int usuarioId);

        Task<MateriaRespuestaDto> CrearAsync(
            CrearMateriaDto dto, int usuarioId);

        Task<bool> ActualizarAsync(
            int id, ActualizarMateriaDto dto, int usuarioId);

        Task<ResultadoEliminarMateria> EliminarAsync(int id, int usuarioId);

    }
}
