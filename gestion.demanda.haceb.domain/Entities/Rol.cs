namespace gestion.demanda.haceb.domain.Entities
{
    /// <summary>
    /// Rol de usuario (Solicitante, GestorTI, Admin).
    /// </summary>
    public sealed class Rol
    {
        public int RolId { get; private set; }
        public string Nombre { get; private set; } = null!;

        private Rol() { }

        public static Rol Crear(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre)) throw new ArgumentException("Nombre es requerido", nameof(nombre));
            return new Rol { Nombre = nombre.Trim() };
        }

        /// <summary>
        /// Reconstruye una entidad desde persistencia.
        /// </summary>
        public static Rol Cargar(int rolId, string nombre)
        {
            return new Rol { RolId = rolId, Nombre = nombre };
        }

        public void Actualizar(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre)) throw new ArgumentException("Nombre es requerido", nameof(nombre));
            Nombre = nombre.Trim();
        }
    }
}
