using FitLife_API.Domain;
using FitLife_API.Dtos;
using FitLife_API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitLife_API.Controllers;

/// <summary>Cria o login do aluno. Somente Admin.</summary>
[ApiController]
[Route("api/alunos/{alunoId:int}/acesso")]
[Authorize(Roles = Perfis.Admin)]
public class AcessoAlunoController : ControllerBase
{
    private readonly IAcessoAlunoService _service;

    public AcessoAlunoController(IAcessoAlunoService service) => _service = service;

    [HttpPost]
    public async Task<ActionResult<AcessoCriadoDto>> Criar(int alunoId, AcessoAlunoDto dto)
    {
        var criado = await _service.CriarAsync(alunoId, dto.Senha);
        return criado is null ? NotFound() : StatusCode(StatusCodes.Status201Created, criado);
    }
}
