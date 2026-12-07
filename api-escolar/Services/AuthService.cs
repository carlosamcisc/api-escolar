using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using api_escolar.Data;
using api_escolar.DTOs.Auth;
using api_escolar.Models;
using api_escolar.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
namespace api_escolar.Services
{
    public class AuthService: IAuthService
    {
        private readonly TareasEscolaresContext _context;
        private readonly IPasswordHasher<Usuario> _passwordHasher;
        private readonly IConfiguration _configuration;

        public AuthService(
            TareasEscolaresContext context,
            IPasswordHasher<Usuario> passwordHasher,
            IConfiguration configuration)
        {
            _context = context;
            _passwordHasher = passwordHasher;
            _configuration = configuration;
        }

        public async Task<AuthRespuestaDto?> RegistrarAsync(RegistroDto dto)
        {
            var correo = dto.Correo.Trim().ToLowerInvariant();

            var existe = await _context.Set<Usuario>()
                .AnyAsync(u => u.Correo == correo);

            if (existe)
                return null;

            var usuario = new Usuario
            {
                Nombre = dto.Nombre.Trim(),
                Correo = correo
            };

            usuario.PasswordHash = _passwordHasher.HashPassword(
                usuario,
                dto.Password);

            _context.Set<Usuario>().Add(usuario);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is SqlException
                { Number: 2601 or 2627 })
            {
                // La restricción UNIQUE también protege ante dos
                // registros simultáneos con el mismo correo.
                _context.Entry(usuario).State = EntityState.Detached;
                return null;
            }

            return CrearRespuesta(usuario);
        }

        public async Task<AuthRespuestaDto?> LoginAsync(LoginDto dto)
        {
            var correo = dto.Correo.Trim().ToLowerInvariant();

            var usuario = await _context.Set<Usuario>()
                .SingleOrDefaultAsync(u => u.Correo == correo);

            if (usuario is null)
                return null;

            var resultado = _passwordHasher.VerifyHashedPassword(
                usuario,
                usuario.PasswordHash,
                dto.Password);

            if (resultado == PasswordVerificationResult.Failed)
                return null;

            if (resultado == PasswordVerificationResult.SuccessRehashNeeded)
            {
                usuario.PasswordHash = _passwordHasher.HashPassword(
                    usuario,
                    dto.Password);

                await _context.SaveChangesAsync();
            }

            return CrearRespuesta(usuario);
        }

        private AuthRespuestaDto CrearRespuesta(Usuario usuario)
        {
            var ahora = DateTime.UtcNow;
            var expiracion = ahora.AddMinutes(60);

            var claims = new[]
            {
            new Claim(
                JwtRegisteredClaimNames.Sub,
                usuario.Id.ToString()),

            new Claim(
                JwtRegisteredClaimNames.Jti,
                Guid.NewGuid().ToString())
        };

            var clave = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));

            var credenciales = new SigningCredentials(
                clave,
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                notBefore: ahora,
                expires: expiracion,
                signingCredentials: credenciales);

            return new AuthRespuestaDto
            {
                UsuarioId = usuario.Id,
                Nombre = usuario.Nombre,
                Correo = usuario.Correo,
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                ExpiracionUtc = expiracion
            };
        }
    }
}
