using AutoMapper;
using gestion.demanda.haceb.application.DTOs.DemandaEstado;
using gestion.demanda.haceb.application.Interfaces;
using gestion.demanda.haceb.domain.Common;
using gestion.demanda.haceb.domain.Entities;
using gestion.demanda.haceb.domain.Ports.Driven;
using gestion.demanda.haceb.domain.Ports.Driving;

namespace gestion.demanda.haceb.application.Services
{
    /// <summary>
    /// Servicio de aplicación para la gestión de estados de demanda.
    /// </summary>
    public class DemandaEstadoService : IDemandaEstadoService
    {
        private readonly IDemandaEstadoRepository _estadoRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public DemandaEstadoService(
            IDemandaEstadoRepository estadoRepository,
            IUnitOfWork unitOfWork,
            IMapper mapper)
        {
            _estadoRepository = estadoRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Result<IEnumerable<DemandaEstadoResponse>>> GetEstadosAsync()
        {
            var estados = await _estadoRepository.ListAsync();
            var response = _mapper.Map<IEnumerable<DemandaEstadoResponse>>(estados);
            return Result<IEnumerable<DemandaEstadoResponse>>.Success(response, "Estados obtenidos exitosamente.");
        }

        public async Task<Result<DemandaEstadoResponse>> GetEstadoByIdAsync(int estadoId)
        {
            var estado = await _estadoRepository.GetByIdAsync(estadoId);

            if (estado == null)
                return Result<DemandaEstadoResponse>.Warning("Estado no encontrado.");

            var response = _mapper.Map<DemandaEstadoResponse>(estado);
            return Result<DemandaEstadoResponse>.Success(response, "Estado obtenido exitosamente.");
        }

        public async Task<Result> CrearEstadoAsync(DemandaEstadoRequestDto request)
        {
            if (await _estadoRepository.ExisteNombreAsync(request.Nombre!))
                return Result.Warning("Ya existe un estado con ese nombre.");

            var estado = DemandaEstado.Crear(request.Nombre!, request.EsFinal, request.Orden);

            await _estadoRepository.AddAsync(estado);
            var filas = await _unitOfWork.SaveChangesAsync();

            if (filas == 0)
                return Result.Error("Error al guardar el estado.");

            return Result.Success("Estado creado exitosamente.");
        }

        public async Task<Result> ActualizarEstadoAsync(DemandaEstadoRequestDto request)
        {
            var estado = await _estadoRepository.GetByIdAsync(request.EstadoId);

            if (estado == null)
                return Result.Warning("Estado no encontrado.");

            if (await _estadoRepository.ExisteNombreAsync(request.Nombre!, request.EstadoId))
                return Result.Warning("Ya existe otro estado con ese nombre.");

            estado.Actualizar(request.Nombre!, request.EsFinal, request.Orden);
            _estadoRepository.Update(estado);

            var filas = await _unitOfWork.SaveChangesAsync();

            if (filas == 0)
                return Result.Error("Error al actualizar el estado.");

            return Result.Success("Estado actualizado exitosamente.");
        }
    }
}
