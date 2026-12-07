using System.ComponentModel.DataAnnotations;
namespace api_escolar.DTOs.Auth
{
    public class RegistroDto
    {
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "El correo no es válido.")]
        [StringLength(150)]
        public string Correo { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        [StringLength(128, MinimumLength = 8,
            ErrorMessage = "La contraseña debe tener entre 8 y 128 caracteres.")]
        public string Password { get; set; } = string.Empty;
    }
}
