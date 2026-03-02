namespace gestion.demanda.haceb.domain.Entities
{
    /// <summary>
    /// Estados posibles de una demanda (Registrada, EnRevision, ...).
    /// </summary>
    public sealed class DemandaEstado
    {
        public int EstadoId { get; private set; }
        public string Nombre { get; private set; } = null!;
        public bool EsFinal { get; private set; }
        public int Orden { get; private set; }

        private DemandaEstado() { }

        public static DemandaEstado Crear(string nombre, bool esFinal, int orden)
        {
            if (string.IsNullOrWhiteSpace(nombre)) throw new ArgumentException("Nombre es requerido", nameof(nombre));
            if (orden < 0) throw new ArgumentOutOfRangeException(nameof(orden), "Orden debe ser >= 0");

            return new DemandaEstado
            {
                Nombre = nombre.Trim(),
                EsFinal = esFinal,
                Orden = orden
            };
        }

        /// <summary>
        /// Reconstruye una entidad desde persistencia.
        /// </summary>
        public static DemandaEstado Cargar(int estadoId, string nombre, bool esFinal, int orden)
        {
            return new DemandaEstado
            {
                EstadoId = estadoId,
                Nombre = nombre,
                EsFinal = esFinal,
                Orden = orden
            };
        }

        public void Actualizar(string nombre, bool esFinal, int orden)
        {
            if (string.IsNullOrWhiteSpace(nombre)) throw new ArgumentException("Nombre es requerido", nameof(nombre));
            if (orden < 0) throw new ArgumentOutOfRangeException(nameof(orden), "Orden debe ser >= 0");

            Nombre = nombre.Trim();
            EsFinal = esFinal;
            Orden = orden;
        }
    }
}
