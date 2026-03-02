using AutoMapper;
using gestion.demanda.haceb.application.DTOs.DemandaTipo;
using gestion.demanda.haceb.application.Interfaces;
using gestion.demanda.haceb.domain.Common;
using gestion.demanda.haceb.domain.Entities;
using gestion.demanda.haceb.domain.Ports.Driven;
using gestion.demanda.haceb.domain.Ports.Driving;

namespace gestion.demanda.haceb.application.Services
{
    /// <summary>
    /// Servicio de aplicación para la gestión de tipos de demanda.
    /// </summary>
    public class DemandaTipoService : IDemandaTipoService
    {
        private readonly IDemandaTipoRepository _tipoRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public DemandaTipoService(
            IDemandaTipoRepository tipoRepository,
            IUnitOfWork unitOfWork,
            IMapper mapper)
        {
            _tipoRepository = tipoRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Result<IEnumerable<DemandaTipoResponse>>> GetTiposAsync(bool? soloActivos = null)
        {
            var tipos = await _tipoRepository.ListAsync(soloActivos);
            var response = _mapper.Map<IEnumerable<DemandaTipoResponse>>(tipos);
            return Result<IEnumerable<DemandaTipoResponse>>.Success(response, "Tipos obtenidos exitosamente.");
        }

        public async Task<Result<DemandaTipoResponse>> GetTipoByIdAsync(int tipoId)
        {
            var tipo = await _tipoRepository.GetByIdAsync(tipoId);

            if (tipo == null)
                return Result<DemandaTipoResponse>.Warning("Tipo no encontrado.");

            var response = _mapper.Map<DemandaTipoResponse>(tipo);
            return Result<DemandaTipoResponse>.Success(response, "Tipo obtenido exitosamente.");
        }

        public async Task<Result> CrearTipoAsync(DemandaTipoRequestDto request)
        {
            if (await _tipoRepository.ExisteNombreAsync(request.Nombre!))
                return Result.Warning("Ya existe un tipo con ese nombre.");

            var tipo = DemandaTipo.Crear(request.Nombre!, request.Activo);

            await _tipoRepository.AddAsync(tipo);
            var filas = await _unitOfWork.SaveChangesAsync();

            if (filas == 0)
                return Result.Error("Error al guardar el tipo.");

            return Result.Success("Tipo creado exitosamente.");
        }

        public async Task<Result> ActualizarTipoAsync(DemandaTipoRequestDto request)
        {
            var tipo = await _tipoRepository.GetByIdAsync(request.TipoId);

            if (tipo == null)
                return Result.Warning("Tipo no encontrado.");

            if (await _tipoRepository.ExisteNombreAsync(request.Nombre!, request.TipoId))
                return Result.Warning("Ya existe otro tipo con ese nombre.");

            tipo.Actualizar(request.Nombre!, request.Activo);
            _tipoRepository.Update(tipo);

            var filas = await _unitOfWork.SaveChangesAsync();

            if (filas == 0)
                return Result.Error("Error al actualizar el tipo.");

            return Result.Success("Tipo actualizado exitosamente.");
        }

        public async Task<Result> ActivarTipoAsync(int tipoId)
        {
            var tipo = await _tipoRepository.GetByIdAsync(tipoId);

            if (tipo == null)
                return Result.Warning("Tipo no encontrado.");

            tipo.Activar();
            _tipoRepository.Update(tipo);

            var filas = await _unitOfWork.SaveChangesAsync();

            if (filas == 0)
                return Result.Error("Error al activar el tipo.");

            return Result.Success("Tipo activado exitosamente.");
        }

        public async Task<Result> InactivarTipoAsync(int tipoId)
        {
            var tipo = await _tipoRepository.GetByIdAsync(tipoId);

            if (tipo == null)
                return Result.Warning("Tipo no encontrado.");

            tipo.Inactivar();
            _tipoRepository.Update(tipo);

            var filas = await _unitOfWork.SaveChangesAsync();

            if (filas == 0)
                return Result.Error("Error al inactivar el tipo.");

            return Result.Success("Tipo inactivado exitosamente.");
        }
    }
}
