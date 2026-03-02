using gestion.demanda.haceb.api.Configuration;
using gestion.demanda.haceb.api.Services;
using gestion.demanda.haceb.application;
using gestion.demanda.haceb.infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ==================== CONFIGURACIÓN ====================

// Configuración de JWT
builder.Services.Configure<JwtSettings>(
    builder.Configuration.GetSection(JwtSettings.SectionName));

// ==================== CAPAS DE LA APLICACIÓN ====================

// Application Layer (Servicios de aplicación, AutoMapper)
builder.Services.AddApplication();

// Infrastructure Layer (Repositorios, DbContext, UnitOfWork)
builder.Services.AddPersistence(builder.Configuration);

// ==================== AUTENTICACIÓN JWT ====================
var jwtSettings = builder.Configuration.GetSection(JwtSettings.SectionName).Get<JwtSettings>()!;

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings.Issuer,
        ValidAudience = jwtSettings.Audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretKey)),
        ClockSkew = TimeSpan.Zero // Sin tolerancia de tiempo
    };
});

builder.Services.AddAuthorization();

// ==================== SERVICIOS DE API ====================

// Servicio de autenticación
builder.Services.AddScoped<IAuthService, AuthService>();

// ==================== CONTROLLERS ====================

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// ==================== SWAGGER CON JWT ====================

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Gestión Demanda Haceb API",
        Version = "v1",
        Description = "API para la gestión de demandas de TI",
        Contact = new OpenApiContact
        {
            Name = "Haceb TI",
            Email = "ti@haceb.com"
        }
    });

    // Configuración de JWT en Swagger
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Ingrese solo el token JWT (sin la palabra 'Bearer'). Swagger añadirá el prefijo 'Bearer ' automáticamente."
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                },
                Scheme = "bearer",
                Name = "Authorization",
                In = ParameterLocation.Header
            },
            Array.Empty<string>()
        }
    });

    // Incluir comentarios XML si existen
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});

// ==================== CORS ====================

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Solo para desarrollo: recrear y poblar la base de datos
// Descomenta la siguiente línea para ejecutar el proceso al iniciar la app
// DatabaseUtils.RecreateAndSeedDatabase(app);

// ==================== MIDDLEWARE PIPELINE ====================

// Swagger (solo en desarrollo)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Gestión Demanda Haceb API v1");
        options.RoutePrefix = "swagger"; // Swagger en /swagger
    });
}

// Solo redirigir a HTTPS si hay un puerto configurado
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseCors("AllowAll");

// Autenticación y Autorización (orden importante)
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();


app.Run();
