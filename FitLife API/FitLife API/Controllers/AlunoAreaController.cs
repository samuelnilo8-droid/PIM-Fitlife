using System.Security.Claims;
using FitLife_API.Domain;
using FitLife_API.Dtos;
using FitLife_API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitLife_API.Controllers;

/// <summary>Área do aluno: cada aluno vê somente os próprios dados.</summary>
[ApiController]
[Route("api/me")]
[Authorize(Roles = Perfis.Aluno)]
public class AlunoAreaController : ControllerBase
{
    private readonly IAlunoAreaService _service;

    public AlunoAreaController(IAlunoAreaService service) => _service = service;

    private int? UsuarioId()
    {
        var valor = User.FindFirstValue("sub") ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(valor, out var id) ? id : null;
    }

    /// <summary>Plano, pagamentos e frequência do aluno logado.</summary>
    [HttpGet("resumo")]
    public async Task<ActionResult<MeuResumoDto>> Resumo()
    {
        var usuarioId = UsuarioId();
        if (usuarioId is null) return Unauthorized();

        var resumo = await _service.ResumoAsync(usuarioId.Value);
        return resumo is null
            ? NotFound(new { erro = "Este usuário não está vinculado a um cadastro de aluno." })
            : Ok(resumo);
    }

    /// <summary>Registra o check-in do próprio aluno (regra RN01).</summary>
    [HttpPost("checkin")]
    public async Task<ActionResult<FrequenciaResponseDto>> Checkin()
    {
        var usuarioId = UsuarioId();
        if (usuarioId is null) return Unauthorized();

        var frequencia = await _service.CheckinAsync(usuarioId.Value);
        return frequencia is null
            ? NotFound(new { erro = "Este usuário não está vinculado a um cadastro de aluno." })
            : StatusCode(StatusCodes.Status201Created, frequencia);
    }
}
