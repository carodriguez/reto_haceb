using AutoMapper;
using gestion.demanda.haceb.application.DTOs.Demanda;
using gestion.demanda.haceb.application.Interfaces;
using gestion.demanda.haceb.domain.Common;
using gestion.demanda.haceb.domain.Entities;
using gestion.demanda.haceb.domain.Enums;
using gestion.demanda.haceb.domain.Ports.Driven;
using gestion.demanda.haceb.domain.Ports.Driving;

namespace gestion.demanda.haceb.application.Services
{
    /// <summary>
    /// Servicio de aplicación para la gestión de demandas.
    /// </summary>
    public class DemandaService : IDemandaService
    {
        private readonly IDemandaRepository _demandaRepository;
        private readonly IDemandaEstadoRepository _estadoRepository;
        private readonly IDemandaTipoRepository _tipoRepository;
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public DemandaService(
            IDemandaRepository demandaRepository,
            IDemandaEstadoRepository estadoRepository,
            IDemandaTipoRepository tipoRepository,
            IUsuarioRepository usuarioRepository,
            IUnitOfWork unitOfWork,
            IMapper mapper)
        {
            _demandaRepository = demandaRepository;
            _estadoRepository = estadoRepository;
            _tipoRepository = tipoRepository;
            _usuarioRepository = usuarioRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Result<IEnumerable<DemandaResponse>>> GetDemandasAsync(
            int? solicitanteId = null,
            int? asignadoAId = null,
            int? tipoId = null,
            int? estadoId = null,
            EnumPrioridad? prioridad = null)
        {
            var demandas = await _demandaRepository.ListAsync(
                solicitanteId, asignadoAId, tipoId, estadoId, prioridad);
            
            var response = _mapper.Map<IEnumerable<DemandaResponse>>(demandas);
            return Result<IEnumerable<DemandaResponse>>.Success(response, "Demandas obtenidas exitosamente.");
        }

        public async Task<Result<DemandaResponse>> GetDemandaByIdAsync(int demandaId)
        {
            var demanda = await _demandaRepository.GetByIdAsync(demandaId);

            if (demanda == null)
                return Result<DemandaResponse>.Warning("Demanda no encontrada.");

            var response = _mapper.Map<DemandaResponse>(demanda);
            return Result<DemandaResponse>.Success(response, "Demanda obtenida exitosamente.");
        }

        public async Task<Result<DemandaResponse>> GetDemandaByCodigoAsync(string codigo)
        {
            var demanda = await _demandaRepository.GetByCodigoAsync(codigo);

            if (demanda == null)
                return Result<DemandaResponse>.Warning("Demanda no encontrada.");

            var response = _mapper.Map<DemandaResponse>(demanda);
            return Result<DemandaResponse>.Success(response, "Demanda obtenida exitosamente.");
        }

        public async Task<Result> CrearDemandaAsync(DemandaRequestDto request)
        {
            // Validar que el tipo de demanda existe
            var tipo = await _tipoRepository.GetByIdAsync(request.TipoId);
            if (tipo == null)
                return Result.Warning($"El tipo de demanda con Id {request.TipoId} no existe.");

            // Validar que el estado existe
            var estado = await _estadoRepository.GetByIdAsync(request.EstadoId);
            if (estado == null)
                return Result.Warning($"El estado con Id {request.EstadoId} no existe.");

            // Validar que el solicitante existe
            var solicitante = await _usuarioRepository.GetByIdAsync(request.SolicitanteId);
            if (solicitante == null)
                return Result.Warning($"El solicitante con Id {request.SolicitanteId} no existe.");

            // Validar que el asignado existe (si se especificó)
            if (request.AsignadoAId.HasValue)
            {
                var asignado = await _usuarioRepository.GetByIdAsync(request.AsignadoAId.Value);
                if (asignado == null)
                    return Result.Warning($"El usuario asignado con Id {request.AsignadoAId.Value} no existe.");
            }

            var demanda = Demanda.Crear(
                request.Titulo!,
                request.Descripcion,
                request.TipoId,
                request.EstadoId,
                request.Prioridad,
                request.SolicitanteId,
                request.AsignadoAId);

            await _demandaRepository.AddAsync(demanda);
            var filas = await _unitOfWork.SaveChangesAsync();

            if (filas == 0)
                return Result.Error("Error al guardar la demanda.");

            return Result.Success("Demanda creada exitosamente.");
        }

        public async Task<Result> ActualizarDemandaAsync(DemandaRequestDto request)
        {
            var demanda = await _demandaRepository.GetByIdAsync(request.DemandaId);

            if (demanda == null)
                return Result.Warning("Demanda no encontrada.");

            demanda.Actualizar(
                request.Titulo!,
                request.Descripcion,
                request.TipoId,
                request.EstadoId,
                request.Prioridad,
                request.AsignadoAId);

            _demandaRepository.Update(demanda);
            var filas = await _unitOfWork.SaveChangesAsync();

            if (filas == 0)
                return Result.Error("Error al actualizar la demanda.");

            return Result.Success("Demanda actualizada exitosamente.");
        }

        public async Task<Result> AsignarDemandaAsync(int demandaId, int asignadoAId)
        {
            var demanda = await _demandaRepository.GetByIdAsync(demandaId);

            if (demanda == null)
                return Result.Warning("Demanda no encontrada.");

            demanda.AsignarA(asignadoAId);
            _demandaRepository.Update(demanda);

            var filas = await _unitOfWork.SaveChangesAsync();

            if (filas == 0)
                return Result.Error("Error al asignar la demanda.");

            return Result.Success("Demanda asignada exitosamente.");
        }

        public async Task<Result> CerrarDemandaAsync(int demandaId)
        {
            var demanda = await _demandaRepository.GetByIdAsync(demandaId);

            if (demanda == null)
                return Result.Warning("Demanda no encontrada.");

            // Buscar el estado final
            var estados = await _estadoRepository.ListAsync();
            var estadoFinal = estados.FirstOrDefault(e => e.EsFinal);

            if (estadoFinal == null)
                return Result.Error("No existe un estado final configurado.");

            demanda.CambiarEstado(estadoFinal.EstadoId);
            demanda.Cerrar();
            _demandaRepository.Update(demanda);

            var filas = await _unitOfWork.SaveChangesAsync();

            if (filas == 0)
                return Result.Error("Error al cerrar la demanda.");

            return Result.Success("Demanda cerrada exitosamente.");
        }
    }
}
