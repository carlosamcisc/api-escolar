using api_escolar.Enums;
namespace api_escolar.DTOs.Tarea
{
    public class TareaRespuestaDto
    {
        public int Id { get; set; }

        public int MateriaId { get; set; }

        public string MateriaNombre { get; set; } = string.Empty;

        public string Titulo { get; set; } = string.Empty;

        public string? Descripcion { get; set; }

        public DateTimeOffset FechaEntrega { get; set; }

        public EstadoTarea Estado { get; set; }

        public PrioridadTarea Prioridad { get; set; }

        public DateTimeOffset FechaCreacion { get; set; }
    }
}
