namespace gestion.demanda.haceb.api.Configuration
{
    /// <summary>
    /// Configuración de JWT desde appsettings.json
    /// </summary>
    public class JwtSettings
    {
        public const string SectionName = "JwtSettings";

        public string SecretKey { get; set; } = null!;
        public string Issuer { get; set; } = null!;
        public string Audience { get; set; } = null!;
        public int ExpirationMinutes { get; set; }
        // Días de expiración para el refresh token (opcional)
        public int RefreshExpirationDays { get; set; } = 7;
    }
}
