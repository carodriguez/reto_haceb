namespace gestion.demanda.haceb.domain.Entities
{
    /// <summary>
    /// Tipos de demanda (Proyecto, Requerimiento, Soporte, ...).
    /// </summary>
    public sealed class DemandaTipo
    {
        public int TipoId { get; private set; }
        public string Nombre { get; private set; } = null!;
        public bool Activo { get; private set; }

        private DemandaTipo() { }

        public static DemandaTipo Crear(string nombre, bool activo = true)
        {
            if (string.IsNullOrWhiteSpace(nombre)) throw new ArgumentException("Nombre es requerido", nameof(nombre));
            return new DemandaTipo { Nombre = nombre.Trim(), Activo = activo };
        }

        /// <summary>
        /// Reconstruye una entidad desde persistencia.
        /// </summary>
        public static DemandaTipo Cargar(int tipoId, string nombre, bool activo)
        {
            return new DemandaTipo { TipoId = tipoId, Nombre = nombre, Activo = activo };
        }

        public void Actualizar(string nombre, bool activo)
        {
            if (string.IsNullOrWhiteSpace(nombre)) throw new ArgumentException("Nombre es requerido", nameof(nombre));
            Nombre = nombre.Trim();
            Activo = activo;
        }

        public void Inactivar() => Activo = false;
        public void Activar() => Activo = true;
    }
}
