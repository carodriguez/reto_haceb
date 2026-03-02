using gestion.demanda.haceb.api.Configuration;
using gestion.demanda.haceb.api.DTOs;
using gestion.demanda.haceb.application.DTOs.Rol;
using gestion.demanda.haceb.domain.Common;
using gestion.demanda.haceb.domain.Entities;
using gestion.demanda.haceb.domain.Ports.Driven;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace gestion.demanda.haceb.api.Services
{
    /// <summary>
    /// Servicio para autenticación y generación de tokens JWT.
    /// </summary>
    public interface IAuthService
    {
        Task<Result<LoginResponseDto>> LoginAsync(LoginRequestDto request);
        Task<Result<LoginResponseDto>> RefreshAsync(string refreshToken);
    }

    /// <summary>
    /// Implementación del servicio de autenticación.
    /// </summary>
    public class AuthService : IAuthService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IRolRepository _rolRepository;
        private readonly JwtSettings _jwtSettings;

        public AuthService(IUsuarioRepository usuarioRepository, IRolRepository rolRepository, IOptions<JwtSettings> jwtSettings)
        {
            _usuarioRepository = usuarioRepository;
            _rolRepository = rolRepository;
            _jwtSettings = jwtSettings.Value;
        }

        public async Task<Result<LoginResponseDto>> LoginAsync(LoginRequestDto request)
        {
            // Buscar usuario
            var usuario = await _usuarioRepository.GetByNombreUsuarioAsync(request.NombreUsuario);

            if (usuario == null)
                return Result<LoginResponseDto>.Warning("Usuario o contraseña incorrectos.");

            // Verificar si está activo
            if (!usuario.Activo)
                return Result<LoginResponseDto>.Warning("El usuario está desactivado.");

            // Verificar contraseña

            if (!gestion.demanda.haceb.domain.Common.PasswordHasher.Verify(usuario.PasswordHash, request.Password))
                return Result<LoginResponseDto>.Warning("Usuario o contraseña incorrectos.");

            // Obtener rol (necesitamos el nombre del rol)
            var rol = await GetRolNombreAsync(usuario.RolId);
            if (rol == null)
                return Result<LoginResponseDto>.Warning("El rol del usuario no es válido.");

            // Generar token
            var token = GenerateJwtToken(usuario, rol.Nombre);
            var expiration = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes);

            // Generar refresh token
            var refreshToken = GenerateRefreshToken(usuario);

            var response = new LoginResponseDto
            {
                Token = token,
                Expiration = expiration,
                RefreshToken = refreshToken,
                UsuarioId = usuario.UsuarioId,
                NombreUsuario = usuario.NombreUsuario,
                NombreCompleto = usuario.NombreCompleto,
                Rol = rol.Nombre
            };

            return Result<LoginResponseDto>.Success(response, "Login exitoso.");
        }

        public async Task<Result<LoginResponseDto>> RefreshAsync(string refreshToken)
        {
            if (string.IsNullOrWhiteSpace(refreshToken))
                return Result<LoginResponseDto>.Warning("Refresh token inválido.");

            var tokenHandler = new JwtSecurityTokenHandler();
            try
            {
                var validationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = _jwtSettings.Issuer,
                    ValidateAudience = true,
                    ValidAudience = _jwtSettings.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SecretKey)),
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.Zero
                };

                var principal = tokenHandler.ValidateToken(refreshToken, validationParameters, out var validatedToken);

                var sub = principal.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
                if (string.IsNullOrWhiteSpace(sub) || !int.TryParse(sub, out var usuarioId))
                    return Result<LoginResponseDto>.Warning("Refresh token inválido.");

                var usuario = await _usuarioRepository.GetByIdAsync(usuarioId);
                if (usuario == null)
                    return Result<LoginResponseDto>.Warning("Usuario no encontrado.");

                if (!usuario.Activo)
                    return Result<LoginResponseDto>.Warning("El usuario está desactivado.");

                var rol = await GetRolNombreAsync(usuario.RolId);
                if (rol == null)
                    return Result<LoginResponseDto>.Warning("El rol del usuario no es válido.");

                var newToken = GenerateJwtToken(usuario, rol.Nombre);
                var expiration = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes);
                var newRefresh = GenerateRefreshToken(usuario);

                var response = new LoginResponseDto
                {
                    Token = newToken,
                    Expiration = expiration,
                    RefreshToken = newRefresh,
                    UsuarioId = usuario.UsuarioId,
                    NombreUsuario = usuario.NombreUsuario,
                    NombreCompleto = usuario.NombreCompleto,
                    Rol = rol.Nombre
                };

                return Result<LoginResponseDto>.Success(response, "Token refreshed");
            }
            catch (SecurityTokenException ex)
            {
                return Result<LoginResponseDto>.Warning("Refresh token inválido.");
            }
            catch (Exception ex)
            {
                return Result<LoginResponseDto>.Error("Error procesando refresh token.");
            }
        }

        private string GenerateJwtToken(Usuario usuario, string rolNombre)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, usuario.UsuarioId.ToString()),
                new Claim(JwtRegisteredClaimNames.UniqueName, usuario.NombreUsuario),
                new Claim(JwtRegisteredClaimNames.Email, usuario.Correo ?? string.Empty),
                new Claim(ClaimTypes.Name, usuario.NombreCompleto),
                new Claim(ClaimTypes.Role, rolNombre),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationMinutes),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private string GenerateRefreshToken(Usuario usuario)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, usuario.UsuarioId.ToString()),
                new Claim(JwtRegisteredClaimNames.UniqueName, usuario.NombreUsuario),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim("typ", "refresh")
            };

            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddDays(_jwtSettings.RefreshExpirationDays),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private async Task<RolRequestDto> GetRolNombreAsync(int rolId)
        {

            var rol = await _rolRepository.GetByIdAsync(rolId);

            if (rol == null)
                return Result<RolRequestDto>.Warning("Listado de roles no encontrado.").Value ?? new RolRequestDto { RolId = rolId, Nombre = "Desconocido" };

            return new RolRequestDto { RolId = rol.RolId, Nombre = rol.Nombre };

        }
    }
}
