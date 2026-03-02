using AutoMapper;
using gestion.demanda.haceb.application.DTOs.Demanda;
using gestion.demanda.haceb.application.DTOs.DemandaEstado;
using gestion.demanda.haceb.application.DTOs.DemandaTipo;
using gestion.demanda.haceb.application.DTOs.Rol;
using gestion.demanda.haceb.application.DTOs.Usuario;
using gestion.demanda.haceb.domain.Entities;

namespace gestion.demanda.haceb.application.Mappers
{
    /// <summary>
    /// Perfiles de AutoMapper para la capa Application.
    /// </summary>
    public class AutoMapperProfilesApplication : Profile
    {
        public AutoMapperProfilesApplication()
        {
            // Usuario
            CreateMap<Usuario, UsuarioResponse>();
            CreateMap<UsuarioRequestDto, Usuario>()
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore());

            // Rol
            CreateMap<Rol, RolResponse>();
            CreateMap<RolRequestDto, Rol>();

            // Demanda
            CreateMap<Demanda, DemandaResponse>()
                .ForMember(dest => dest.PrioridadNombre, opt => opt.MapFrom(src => src.Prioridad.ToString()))
                .ForMember(dest => dest.TipoNombre, opt => opt.MapFrom(src => src.Tipo != null ? src.Tipo.Nombre : null))
                .ForMember(dest => dest.EstadoNombre, opt => opt.MapFrom(src => src.Estado != null ? src.Estado.Nombre : null))
                .ForMember(dest => dest.SolicitanteNombre, opt => opt.MapFrom(src => src.Solicitante != null ? src.Solicitante.NombreCompleto : null))
                .ForMember(dest => dest.AsignadoANombre, opt => opt.MapFrom(src => src.AsignadoA != null ? src.AsignadoA.NombreCompleto : null));
            CreateMap<DemandaRequestDto, Demanda>();

            // DemandaTipo
            CreateMap<DemandaTipo, DemandaTipoResponse>();
            CreateMap<DemandaTipoRequestDto, DemandaTipo>();

            // DemandaEstado
            CreateMap<DemandaEstado, DemandaEstadoResponse>();
            CreateMap<DemandaEstadoRequestDto, DemandaEstado>();
        }
    }
}
