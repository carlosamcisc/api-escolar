using api_escolar.DTOs.Auth;

namespace api_escolar.Services.Interfaces
{
    public interface IAuthService
    {
        Task<AuthRespuestaDto?> RegistrarAsync(RegistroDto dto);
        Task<AuthRespuestaDto?> LoginAsync(LoginDto dto);
    }
}
