using System.Security.Claims;
using FitLife_API.Dtos;
using FitLife_API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitLife_API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _service;

    public AuthController(IAuthService service) => _service = service;

    /// <summary>Faz login e devolve um token JWT para ser enviado no header Authorization: Bearer {token}.</summary>
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<LoginResponseDto>> Login(LoginDto dto)
    {
        var resultado = await _service.LoginAsync(dto);
        return resultado is null
            ? Unauthorized(new { erro = "E-mail ou senha inválidos." })
            : Ok(resultado);
    }

    /// <summary>Mostra quem está logado (útil para testar o token).</summary>
    [HttpGet("me")]
    [Authorize]
    public IActionResult Me() => Ok(new
    {
        id = User.FindFirstValue("sub"),
        email = User.FindFirstValue("email"),
        perfil = User.FindFirstValue("role"),
    });
}
