using System.ComponentModel.DataAnnotations;
namespace api_escolar.DTOs.Auth
{
    public class LoginDto
    {
        [Required(ErrorMessage = "El correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "El correo no es válido.")]
        [StringLength(150)]
        public string Correo { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        [StringLength(128)]
        public string Password { get; set; } = string.Empty;
    }
}
