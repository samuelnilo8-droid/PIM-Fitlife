using FitLife_API.Dtos;
using FitLife_API.Services;
using FitLife_API.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitLife_API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PlanosController : ControllerBase
{
    private readonly IPlanoService _service;

    public PlanosController(IPlanoService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PlanoResponseDto>>> Listar()
        => Ok(await _service.ListarAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PlanoResponseDto>> Obter(int id)
    {
        var plano = await _service.ObterAsync(id);
        return plano is null ? NotFound() : Ok(plano);
    }

    [Authorize(Roles = Perfis.Admin)]
    [HttpPost]
    public async Task<ActionResult<PlanoResponseDto>> Criar(PlanoCreateDto dto)
    {
        var criado = await _service.CriarAsync(dto);
        return CreatedAtAction(nameof(Obter), new { id = criado.Id }, criado);
    }

    [Authorize(Roles = Perfis.Admin)]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<PlanoResponseDto>> Atualizar(int id, PlanoUpdateDto dto)
    {
        var atualizado = await _service.AtualizarAsync(id, dto);
        return atualizado is null ? NotFound() : Ok(atualizado);
    }

    [Authorize(Roles = Perfis.Admin)]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id)
        => await _service.ExcluirAsync(id) ? NoContent() : NotFound();
}
