using FitLife_API.Dtos;
using FitLife_API.Services;
using FitLife_API.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitLife_API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = Perfis.AdminOuRecepcao)]
public class MatriculasController : ControllerBase
{
    private readonly IMatriculaService _service;

    public MatriculasController(IMatriculaService service) => _service = service;

    /// <summary>Lista matrículas. Filtros opcionais: ?alunoId=1 e ?status=Ativa</summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<MatriculaResponseDto>>> Listar([FromQuery] int? alunoId, [FromQuery] string? status)
        => Ok(await _service.ListarAsync(alunoId, status));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<MatriculaResponseDto>> Obter(int id)
    {
        var matricula = await _service.ObterAsync(id);
        return matricula is null ? NotFound() : Ok(matricula);
    }

    /// <summary>Matricula um aluno num plano e gera a primeira cobrança (pendente).</summary>
    [HttpPost]
    public async Task<ActionResult<MatriculaResponseDto>> Criar(MatriculaCreateDto dto)
    {
        var criada = await _service.CriarAsync(dto);
        return CreatedAtAction(nameof(Obter), new { id = criada.Id }, criada);
    }

    /// <summary>Cancela a matrícula e as cobranças pendentes dela.</summary>
    [HttpPost("{id:int}/cancelar")]
    public async Task<ActionResult<MatriculaResponseDto>> Cancelar(int id)
    {
        var cancelada = await _service.CancelarAsync(id);
        return cancelada is null ? NotFound() : Ok(cancelada);
    }
}
