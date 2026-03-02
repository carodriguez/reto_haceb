using gestion.demanda.haceb.domain.Enums;

namespace gestion.demanda.haceb.domain.Entities
{
    /// <summary>
    /// Entidad Demanda con metadatos y reglas básicas de dominio.
    /// </summary>
    public sealed class Demanda
    {
        public int DemandaId { get; private set; }
        public string Codigo { get; private set; } = null!;
        public string Titulo { get; private set; } = null!;
        public string? Descripcion { get; private set; }

        public int TipoId { get; private set; }

        public int EstadoId { get; private set; }
        public EnumPrioridad Prioridad { get; private set; }

        public int SolicitanteId { get; private set; }
        public int? AsignadoAId { get; private set; }

        public DateTime FechaCreacion { get; private set; }
        public DateTime FechaActualizacion { get; private set; }
        public DateTime? FechaCierre { get; private set; }

        // Propiedades de navegación (solo lectura, pobladas desde persistencia)
        public DemandaTipo? Tipo { get; private set; }
        public DemandaEstado? Estado { get; private set; }
        public Usuario? Solicitante { get; private set; }
        public Usuario? AsignadoA { get; private set; }

        private Demanda() { }

        public static Demanda Crear(
            string titulo,
            string? descripcion,
            int tipoId,
            int estadoId,
            EnumPrioridad prioridad,
            int solicitanteId,
            int? asignadoAId = null)
        {
            if (string.IsNullOrWhiteSpace(titulo)) throw new ArgumentException("Titulo es requerido", nameof(titulo));

            var ahora = DateTime.Now;

            return new Demanda
            {
                Titulo = titulo.Trim(),
                Descripcion = string.IsNullOrWhiteSpace(descripcion) ? null : descripcion.Trim(),
                TipoId = tipoId,
                EstadoId = estadoId,
                Prioridad = prioridad,
                SolicitanteId = solicitanteId,
                AsignadoAId = asignadoAId,
                FechaCreacion = ahora,
                FechaActualizacion = ahora,
                FechaCierre = null,
                Codigo = string.Empty
            };
        }

        /// <summary>
        /// Reconstruye una entidad desde persistencia.
        /// </summary>
        public static Demanda Cargar(
            int demandaId,
            string codigo,
            string titulo,
            string? descripcion,
            int tipoId,
            int estadoId,
            EnumPrioridad prioridad,
            int solicitanteId,
            int? asignadoAId,
            DateTime fechaCreacion,
            DateTime fechaActualizacion,
            DateTime? fechaCierre)
        {
            return new Demanda
            {
                DemandaId = demandaId,
                Codigo = codigo,
                Titulo = titulo,
                Descripcion = descripcion,
                TipoId = tipoId,
                EstadoId = estadoId,
                Prioridad = prioridad,
                SolicitanteId = solicitanteId,
                AsignadoAId = asignadoAId,
                FechaCreacion = fechaCreacion,
                FechaActualizacion = fechaActualizacion,
                FechaCierre = fechaCierre
            };
        }

        public void SetCodigoFromId(int id)
        {
            Codigo = $"DEM-{DateTime.Now.Year}-{id:000000}";
            FechaActualizacion = DateTime.Now;
        }

        public void Actualizar(string titulo, string? descripcion, int tipoId, int estadoId, EnumPrioridad prioridad, int? asignadoAId)
        {
            if (string.IsNullOrWhiteSpace(titulo)) throw new ArgumentException("Titulo es requerido", nameof(titulo));

            Titulo = titulo.Trim();
            Descripcion = string.IsNullOrWhiteSpace(descripcion) ? null : descripcion.Trim();
            TipoId = tipoId;
            EstadoId = estadoId;
            Prioridad = prioridad;
            AsignadoAId = asignadoAId;
            FechaActualizacion = DateTime.Now;
        }

        public void AsignarA(int asignadoAId)
        {
            AsignadoAId = asignadoAId;
            FechaActualizacion = DateTime.Now;
        }

        public void CambiarEstado(int nuevoEstadoId)
        {
            EstadoId = nuevoEstadoId;
            FechaActualizacion = DateTime.Now;
        }

        public void Cerrar()
        {
            FechaCierre = DateTime.Now;
            FechaActualizacion = DateTime.Now;
        }
    }
}
