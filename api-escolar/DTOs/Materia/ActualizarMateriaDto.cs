using System.ComponentModel.DataAnnotations;
namespace api_escolar.DTOs.Materia
{
    public class ActualizarMateriaDto
    {
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(150)]
        public string? Profesor { get; set; }

        [RegularExpression(
            @"^#[0-9a-fA-F]{6}$",
            ErrorMessage = "El color debe tener el formato #34618D.")]
        public string? Color { get; set; }
    }
}
