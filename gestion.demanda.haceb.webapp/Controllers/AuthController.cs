using gestion.demanda.haceb.webapp.DTOs;
using gestion.demanda.haceb.webapp.Services;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Collections.Generic;

namespace gestion.demanda.haceb.webapp.Controllers;

/// <summary>
/// Controller para autenticación.
/// </summary>
public class AuthController : Controller
{
    private readonly IApiClient _apiClient;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IApiClient apiClient, ILogger<AuthController> logger)
    {
        _apiClient = apiClient;
        _logger = logger;
    }

    [HttpGet]
    public IActionResult Login()
    {
        // Si ya está autenticado, redirigir al home
        if (!string.IsNullOrEmpty(HttpContext.Session.GetString(ApiClient.TokenSessionKey)))
        {
            return RedirectToAction("Index", "Home");
        }

        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        if (!ModelState.IsValid)
        {
            return View(request);
        }

        var result = await _apiClient.PostAnonymousAsync<LoginResponse, LoginRequest>("api/auth/login", request);

        if (!result.IsSuccess || result.Data is null)
        {
            _logger.LogWarning("Login fallido para usuario: {Usuario}", request.NombreUsuario);
            ModelState.AddModelError(string.Empty, result.Message);
            return View(request);
        }

        // Guardar token y datos del usuario en sesión
        HttpContext.Session.SetString(ApiClient.TokenSessionKey, result.Data.Token);
        // Guardar refresh token si la API lo devuelve
        if (!string.IsNullOrWhiteSpace(result.Data.RefreshToken))
        {
            HttpContext.Session.SetString("RefreshToken", result.Data.RefreshToken);
        }
        HttpContext.Session.SetString("UsuarioId", result.Data.UsuarioId.ToString());
        HttpContext.Session.SetString("NombreUsuario", result.Data.NombreUsuario);
        HttpContext.Session.SetString("NombreCompleto", result.Data.NombreCompleto);
        HttpContext.Session.SetString("Rol", result.Data.Rol);

        // Crear claims para Cookie Authentication
        var userClaims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, result.Data.UsuarioId.ToString()),
            new Claim(ClaimTypes.Name, result.Data.NombreUsuario),
            new Claim("FullName", result.Data.NombreCompleto ?? string.Empty),
            new Claim("Rol", result.Data.Rol ?? string.Empty),
            new Claim(ClaimTypes.Role, result.Data.Rol ?? string.Empty),
            new Claim("Token", result.Data.Token ?? string.Empty)
        };

        

        var claimsIdentity = new ClaimsIdentity(userClaims, CookieAuthenticationDefaults.AuthenticationScheme);

        var authProperties = new AuthenticationProperties
        {
            // Se vence en 8 hrs (ajustable)
            ExpiresUtc = DateTime.Now.AddHours(8),
           
        };

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(claimsIdentity),
            authProperties);

        _logger.LogInformation("Usuario {Usuario} autenticado correctamente.", result.Data.NombreUsuario);

        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        // Cerrar sesión de cookie y limpiar sesión
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }
}
