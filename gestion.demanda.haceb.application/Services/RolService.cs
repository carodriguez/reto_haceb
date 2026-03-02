using AutoMapper;
using gestion.demanda.haceb.application.DTOs.Rol;
using gestion.demanda.haceb.application.Interfaces;
using gestion.demanda.haceb.domain.Common;
using gestion.demanda.haceb.domain.Entities;
using gestion.demanda.haceb.domain.Ports.Driven;
using gestion.demanda.haceb.domain.Ports.Driving;

namespace gestion.demanda.haceb.application.Services
{
    /// <summary>
    /// Servicio de aplicación para la gestión de roles.
    /// </summary>
    public class RolService : IRolService
    {
        private readonly IRolRepository _rolRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public RolService(
            IRolRepository rolRepository,
            IUnitOfWork unitOfWork,
            IMapper mapper)
        {
            _rolRepository = rolRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Result<IEnumerable<RolResponse>>> GetRolesAsync()
        {
            var roles = await _rolRepository.ListAsync();
            var response = _mapper.Map<IEnumerable<RolResponse>>(roles);
            return Result<IEnumerable<RolResponse>>.Success(response, "Roles obtenidos exitosamente.");
        }

        public async Task<Result<RolResponse>> GetRolByIdAsync(int rolId)
        {
            var rol = await _rolRepository.GetByIdAsync(rolId);

            if (rol == null)
                return Result<RolResponse>.Warning("Rol no encontrado.");

            var response = _mapper.Map<RolResponse>(rol);
            return Result<RolResponse>.Success(response, "Rol obtenido exitosamente.");
        }

        public async Task<Result> CrearRolAsync(RolRequestDto request)
        {
            if (await _rolRepository.ExisteNombreAsync(request.Nombre!))
                return Result.Warning("Ya existe un rol con ese nombre.");

            var rol = Rol.Crear(request.Nombre!);

            await _rolRepository.AddAsync(rol);
            var filas = await _unitOfWork.SaveChangesAsync();

            if (filas == 0)
                return Result.Error("Error al guardar el rol.");

            return Result.Success("Rol creado exitosamente.");
        }

        public async Task<Result> ActualizarRolAsync(RolRequestDto request)
        {
            var rol = await _rolRepository.GetByIdAsync(request.RolId);

            if (rol == null)
                return Result.Warning("Rol no encontrado.");

            if (await _rolRepository.ExisteNombreAsync(request.Nombre!, request.RolId))
                return Result.Warning("Ya existe otro rol con ese nombre.");

            rol.Actualizar(request.Nombre!);
            _rolRepository.Update(rol);

            var filas = await _unitOfWork.SaveChangesAsync();

            if (filas == 0)
                return Result.Error("Error al actualizar el rol.");

            return Result.Success("Rol actualizado exitosamente.");
        }
    }
}
