using AutoMapper;
using gestion.demanda.haceb.application.DTOs.Usuario;
using gestion.demanda.haceb.application.Interfaces;
using gestion.demanda.haceb.domain.Common;
using gestion.demanda.haceb.domain.Entities;
using gestion.demanda.haceb.domain.Ports.Driven;
using gestion.demanda.haceb.domain.Ports.Driving;

namespace gestion.demanda.haceb.application.Services
{
    /// <summary>
    /// Servicio de aplicación para la gestión de usuarios.
    /// </summary>
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UsuarioService(
            IUsuarioRepository usuarioRepository,
            IUnitOfWork unitOfWork,
            IMapper mapper)
        {
            _usuarioRepository = usuarioRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Result<IEnumerable<UsuarioResponse>>> GetUsuariosAsync(bool? soloActivos = null)
        {
            var usuarios = await _usuarioRepository.ListAsync(soloActivos);
            var response = _mapper.Map<IEnumerable<UsuarioResponse>>(usuarios);
            return Result<IEnumerable<UsuarioResponse>>.Success(response, "Usuarios obtenidos exitosamente.");
        }

        public async Task<Result<UsuarioResponse>> GetUsuarioByIdAsync(int usuarioId)
        {
            var usuario = await _usuarioRepository.GetByIdAsync(usuarioId);

            if (usuario == null)
                return Result<UsuarioResponse>.Warning("Usuario no encontrado.");

            var response = _mapper.Map<UsuarioResponse>(usuario);
            return Result<UsuarioResponse>.Success(response, "Usuario obtenido exitosamente.");
        }

        public async Task<Result> CrearUsuarioAsync(UsuarioRequestDto request)
        {
            // Validar que no exista el nombre de usuario
            if (await _usuarioRepository.ExisteNombreUsuarioAsync(request.NombreUsuario!))
                return Result.Warning("Ya existe un usuario con ese nombre de usuario.");

            // Validar correo si se proporciona
            if (!string.IsNullOrWhiteSpace(request.Correo))
            {
                if (await _usuarioRepository.ExisteCorreoAsync(request.Correo))
                    return Result.Warning("Ya existe un usuario con ese correo.");
            }

            var usuario = Usuario.Crear(
                request.NombreUsuario!,
                request.NombreCompleto!,
                request.Correo,
                request.Password!,
                request.RolId);

            await _usuarioRepository.AddAsync(usuario);
            var filas = await _unitOfWork.SaveChangesAsync();

            if (filas == 0)
                return Result.Error("Error al guardar el usuario.");

            return Result.Success("Usuario creado exitosamente.");
        }

        public async Task<Result> ActualizarUsuarioAsync(UsuarioRequestDto request)
        {
            var usuario = await _usuarioRepository.GetByIdAsync(request.UsuarioId);

            if (usuario == null)
                return Result.Warning("Usuario no encontrado.");

            // Validar correo si se proporciona
            if (!string.IsNullOrWhiteSpace(request.Correo))
            {
                if (await _usuarioRepository.ExisteCorreoAsync(request.Correo, request.UsuarioId))
                    return Result.Warning("Ya existe otro usuario con ese correo.");
            }

            usuario.Actualizar(request.NombreCompleto!, request.Correo, request.RolId);
            _usuarioRepository.Update(usuario);

            var filas = await _unitOfWork.SaveChangesAsync();

            if (filas == 0)
                return Result.Error("Error al actualizar el usuario.");

            return Result.Success("Usuario actualizado exitosamente.");
        }

        public async Task<Result> CambiarPasswordAsync(int usuarioId, string nuevaPassword)
        {
            var usuario = await _usuarioRepository.GetByIdAsync(usuarioId);

            if (usuario == null)
                return Result.Warning("Usuario no encontrado.");

            usuario.CambiarPassword(nuevaPassword);
            _usuarioRepository.Update(usuario);

            var filas = await _unitOfWork.SaveChangesAsync();

            if (filas == 0)
                return Result.Error("Error al cambiar la contraseña.");

            return Result.Success("Contraseña actualizada exitosamente.");
        }

        public async Task<Result> ActivarUsuarioAsync(int usuarioId)
        {
            var usuario = await _usuarioRepository.GetByIdAsync(usuarioId);

            if (usuario == null)
                return Result.Warning("Usuario no encontrado.");

            usuario.Activar();
            _usuarioRepository.Update(usuario);

            var filas = await _unitOfWork.SaveChangesAsync();

            if (filas == 0)
                return Result.Error("Error al activar el usuario.");

            return Result.Success("Usuario activado exitosamente.");
        }

        public async Task<Result> DesactivarUsuarioAsync(int usuarioId)
        {
            var usuario = await _usuarioRepository.GetByIdAsync(usuarioId);

            if (usuario == null)
                return Result.Warning("Usuario no encontrado.");

            usuario.Desactivar();
            _usuarioRepository.Update(usuario);

            var filas = await _unitOfWork.SaveChangesAsync();

            if (filas == 0)
                return Result.Error("Error al desactivar el usuario.");

            return Result.Success("Usuario desactivado exitosamente.");
        }
    }
}
