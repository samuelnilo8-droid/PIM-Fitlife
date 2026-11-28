using FitLife_API.Domain;
using FitLife_API.Dtos;
using FitLife_API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitLife_API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = Perfis.AdminOuRecepcao)]
public class AlunosController : ControllerBase
{
    private readonly IAlunoService _service;

    public AlunosController(IAlunoService service) => _service = service;

    /// <summary>Lista alunos. Use ?ativo=true ou ?ativo=false para filtrar.</summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<AlunoResponseDto>>> Listar([FromQuery] bool? ativo)
        => Ok(await _service.ListarAsync(ativo));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AlunoResponseDto>> Obter(int id)
    {
        var aluno = await _service.ObterAsync(id);
        return aluno is null ? NotFound() : Ok(aluno);
    }

    [HttpPost]
    public async Task<ActionResult<AlunoResponseDto>> Criar(AlunoCreateDto dto)
    {
        try
        {
            var criado = await _service.CriarAsync(dto);
            return CreatedAtAction(nameof(Obter), new { id = criado.Id }, criado);
        }
        catch (ArgumentException ex) { return BadRequest(new { erro = ex.Message }); }
        catch (RegraNegocioException ex) { return Conflict(new { erro = ex.Message }); }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<AlunoResponseDto>> Atualizar(int id, AlunoUpdateDto dto)
    {
        try
        {
            var atualizado = await _service.AtualizarAsync(id, dto);
            return atualizado is null ? NotFound() : Ok(atualizado);
        }
        catch (ArgumentException ex) { return BadRequest(new { erro = ex.Message }); }
        catch (RegraNegocioException ex) { return Conflict(new { erro = ex.Message }); }
    }

    /// <summary>Inativa o aluno (exclusão lógica).</summary>
    [Authorize(Roles = Perfis.Admin)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Inativar(int id)
        => await _service.InativarAsync(id) ? NoContent() : NotFound();
}
