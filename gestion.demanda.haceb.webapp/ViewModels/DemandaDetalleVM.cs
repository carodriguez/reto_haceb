namespace gestion.demanda.haceb.webapp.ViewModels
{
    /// <summary>
    /// ViewModel para mostrar el detalle de una demanda en modal.
    /// </summary>
    public class DemandaDetalleVM
    {
        public int DemandaId { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Titulo { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public string TipoNombre { get; set; } = string.Empty;
        public string EstadoNombre { get; set; } = string.Empty;
        public string PrioridadNombre { get; set; } = string.Empty;
        public string SolicitanteNombre { get; set; } = string.Empty;
        public string? AsignadoANombre { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime FechaActualizacion { get; set; }
        public DateTime? FechaCierre { get; set; }

        /// <summary>
        /// Indica si la demanda está cerrada.
        /// </summary>
        public bool EstaCerrada => FechaCierre.HasValue;
    }
}
