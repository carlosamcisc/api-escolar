using System.ComponentModel.DataAnnotations;
using api_escolar.Enums;
namespace api_escolar.DTOs.Tarea
{
    public class ActualizarTareaDto
    {
        [Range(1, int.MaxValue,
       ErrorMessage = "Selecciona una materia válida.")]
        public int MateriaId { get; set; }

        [Required(ErrorMessage = "El título es obligatorio.")]
        [StringLength(150)]
        public string Titulo { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Descripcion { get; set; }

        [Required(ErrorMessage = "La fecha de entrega es obligatoria.")]
        public DateTimeOffset? FechaEntrega { get; set; }

        [Required(ErrorMessage = "El estado es obligatorio.")]
        [EnumDataType(typeof(EstadoTarea),
            ErrorMessage = "El estado debe ser 0, 1 o 2.")]
        public EstadoTarea? Estado { get; set; }

        [Required(ErrorMessage = "La prioridad es obligatoria.")]
        [EnumDataType(typeof(PrioridadTarea),
            ErrorMessage = "La prioridad debe ser 0, 1 o 2.")]
        public PrioridadTarea? Prioridad { get; set; }
    }
}
