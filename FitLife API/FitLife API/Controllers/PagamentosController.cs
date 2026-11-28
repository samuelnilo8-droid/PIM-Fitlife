using FitLife_API.Dtos;
using FitLife_API.Services;
using FitLife_API.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitLife_API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = Perfis.AdminOuRecepcao)]
public class PagamentosController : ControllerBase
{
    private readonly IPagamentoService _service;

    public PagamentosController(IPagamentoService service) => _service = service;

    /// <summary>Lista pagamentos. Filtros opcionais: ?status=Pendente|Pago|Cancelado, ?alunoId=, ?matriculaId=</summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<PagamentoResponseDto>>> Listar(
        [FromQuery] string? status, [FromQuery] int? alunoId, [FromQuery] int? matriculaId)
        => Ok(await _service.ListarAsync(status, alunoId, matriculaId));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PagamentoResponseDto>> Obter(int id)
    {
        var pagamento = await _service.ObterAsync(id);
        return pagamento is null ? NotFound() : Ok(pagamento);
    }

    /// <summary>Gera uma nova cobrança (pendente) para uma matrícula ativa.</summary>
    [HttpPost]
    public async Task<ActionResult<PagamentoResponseDto>> Criar(PagamentoCreateDto dto)
    {
        var criado = await _service.CriarAsync(dto);
        return CreatedAtAction(nameof(Obter), new { id = criado.Id }, criado);
    }

    /// <summary>Registra o pagamento (Pendente → Pago).</summary>
    [HttpPost("{id:int}/pagar")]
    public async Task<ActionResult<PagamentoResponseDto>> Pagar(int id, PagamentoPagarDto dto)
    {
        var pago = await _service.PagarAsync(id, dto);
        return pago is null ? NotFound() : Ok(pago);
    }

    /// <summary>Cancela uma cobrança pendente.</summary>
    [Authorize(Roles = Perfis.Admin)]
    [HttpPost("{id:int}/cancelar")]
    public async Task<ActionResult<PagamentoResponseDto>> Cancelar(int id)
    {
        var cancelado = await _service.CancelarAsync(id);
        return cancelado is null ? NotFound() : Ok(cancelado);
    }
}
