using gestion.demanda.haceb.domain.Common;

namespace gestion.demanda.haceb.domain.Entities
{
    /// <summary>
    /// Entidad Usuario del dominio.
    /// </summary>
    public sealed class Usuario
    {
        public int UsuarioId { get; private set; }
        public string NombreUsuario { get; private set; } = null!;
        public string NombreCompleto { get; private set; } = null!;
        public string? Correo { get; private set; }
        public string PasswordHash { get; private set; } = null!;
        public int RolId { get; private set; }
        public bool Activo { get; private set; }

        private Usuario() { }

        /// <summary>
        /// Factory para crear un nuevo usuario. Hashea la contraseña internamente.
        /// </summary>
        public static Usuario Crear(string nombreUsuario, string nombreCompleto, string? correo, string password, int rolId)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario)) throw new ArgumentException("NombreUsuario es requerido", nameof(nombreUsuario));
            if (string.IsNullOrWhiteSpace(nombreCompleto)) throw new ArgumentException("NombreCompleto es requerido", nameof(nombreCompleto));
            if (string.IsNullOrWhiteSpace(password)) throw new ArgumentException("Password es requerido", nameof(password));

            return new Usuario
            {
                NombreUsuario = nombreUsuario.Trim().ToLowerInvariant(),
                NombreCompleto = nombreCompleto.Trim(),
                Correo = string.IsNullOrWhiteSpace(correo) ? null : correo.Trim(),
                PasswordHash = PasswordHasher.Hash(password),
                RolId = rolId,
                Activo = true
            };
        }

        /// <summary>
        /// Reconstruye una entidad desde persistencia (sin validaciones ni hash).
        /// </summary>
        public static Usuario Cargar(int usuarioId, string nombreUsuario, string nombreCompleto, string? correo, string passwordHash, int rolId, bool activo)
        {
            return new Usuario
            {
                UsuarioId = usuarioId,
                NombreUsuario = nombreUsuario,
                NombreCompleto = nombreCompleto,
                Correo = correo,
                PasswordHash = passwordHash,
                RolId = rolId,
                Activo = activo
            };
        }

        public void Actualizar(string nombreCompleto, string? correo, int rolId)
        {
            if (string.IsNullOrWhiteSpace(nombreCompleto)) throw new ArgumentException("NombreCompleto es requerido", nameof(nombreCompleto));

            NombreCompleto = nombreCompleto.Trim();
            Correo = string.IsNullOrWhiteSpace(correo) ? null : correo.Trim();
            RolId = rolId;
        }

        public void CambiarPassword(string nuevaPassword)
        {
            if (string.IsNullOrWhiteSpace(nuevaPassword)) throw new ArgumentException("Password es requerido", nameof(nuevaPassword));
            PasswordHash = PasswordHasher.Hash(nuevaPassword);
        }

        public void Activar() => Activo = true;
        public void Desactivar() => Activo = false;
    }
}
