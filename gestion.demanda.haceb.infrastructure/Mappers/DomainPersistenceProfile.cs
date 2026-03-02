using AutoMapper;
using gestion.demanda.haceb.infrastructure.Models;
using Domain = gestion.demanda.haceb.domain.Entities;

namespace gestion.demanda.haceb.infrastructure.Mappers
{
    /// <summary>
    /// Perfiles de AutoMapper para mapeo entre Domain y Models de persistencia.
    /// </summary>
    internal sealed class DomainPersistenceProfile : Profile
    {
        public DomainPersistenceProfile()
        {
            // Usuario: Model → Domain
            CreateMap<UsuarioModel, Domain.Usuario>()
                .ConstructUsing(src => Domain.Usuario.Cargar(
                    src.UsuarioId,
                    src.NombreUsuario,
                    src.NombreCompleto,
                    src.Correo,
                    src.PasswordHash,
                    src.RolId,
                    src.Activo));

            // Usuario: Domain → Model
            CreateMap<Domain.Usuario, UsuarioModel>()
                .ForMember(d => d.Rol, opt => opt.Ignore())
                .ForMember(d => d.DemandasSolicitadas, opt => opt.Ignore())
                .ForMember(d => d.DemandasAsignadas, opt => opt.Ignore());

            // Rol: Model → Domain
            CreateMap<RolModel, Domain.Rol>()
                .ConstructUsing(src => Domain.Rol.Cargar(src.RolId, src.Nombre));

            // Rol: Domain → Model
            CreateMap<Domain.Rol, RolModel>()
                .ForMember(d => d.Usuarios, opt => opt.Ignore());

            // Demanda: Model → Domain
            CreateMap<DemandaModel, Domain.Demanda>()
                .ConstructUsing(src => Domain.Demanda.Cargar(
                    src.DemandaId,
                    src.Codigo,
                    src.Titulo,
                    src.Descripcion,
                    src.TipoId,
                    src.EstadoId,
                    src.Prioridad,
                    src.SolicitanteId,
                    src.AsignadoAId,
                    src.FechaCreacion,
                    src.FechaActualizacion,
                    src.FechaCierre))
                .AfterMap((src, dest, context) =>
                {
                    // Mapear propiedades de navegación usando reflection (setters privados)
                    if (src.Tipo != null)
                        typeof(Domain.Demanda).GetProperty(nameof(Domain.Demanda.Tipo))!
                            .SetValue(dest, context.Mapper.Map<Domain.DemandaTipo>(src.Tipo));

                    if (src.Estado != null)
                        typeof(Domain.Demanda).GetProperty(nameof(Domain.Demanda.Estado))!
                            .SetValue(dest, context.Mapper.Map<Domain.DemandaEstado>(src.Estado));

                    if (src.Solicitante != null)
                        typeof(Domain.Demanda).GetProperty(nameof(Domain.Demanda.Solicitante))!
                            .SetValue(dest, context.Mapper.Map<Domain.Usuario>(src.Solicitante));

                    if (src.AsignadoA != null)
                        typeof(Domain.Demanda).GetProperty(nameof(Domain.Demanda.AsignadoA))!
                            .SetValue(dest, context.Mapper.Map<Domain.Usuario>(src.AsignadoA));
                });

            // Demanda: Domain → Model
            CreateMap<Domain.Demanda, DemandaModel>()
                .ForMember(d => d.Tipo, opt => opt.Ignore())
                .ForMember(d => d.Estado, opt => opt.Ignore())
                .ForMember(d => d.Solicitante, opt => opt.Ignore())
                .ForMember(d => d.AsignadoA, opt => opt.Ignore());

            // DemandaTipo: Model → Domain
            CreateMap<DemandaTipoModel, Domain.DemandaTipo>()
                .ConstructUsing(src => Domain.DemandaTipo.Cargar(src.TipoId, src.Nombre, src.Activo));

            // DemandaTipo: Domain → Model
            CreateMap<Domain.DemandaTipo, DemandaTipoModel>()
                .ForMember(d => d.Demandas, opt => opt.Ignore());

            // DemandaEstado: Model → Domain
            CreateMap<DemandaEstadoModel, Domain.DemandaEstado>()
                .ConstructUsing(src => Domain.DemandaEstado.Cargar(src.EstadoId, src.Nombre, src.EsFinal, src.Orden));

            // DemandaEstado: Domain → Model
            CreateMap<Domain.DemandaEstado, DemandaEstadoModel>()
                .ForMember(d => d.Demandas, opt => opt.Ignore());
        }
    }
}
