namespace api_escolar.DTOs.Auth
{
    public class AuthRespuestaDto
    {
        public int UsuarioId { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string Correo { get; set; } = string.Empty;

        public string Token { get; set; } = string.Empty;

        public DateTime ExpiracionUtc { get; set; }
    }
}
