using FitLife_API.Dtos;
using FitLife_API.Services;
using FitLife_API.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitLife_API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RelatoriosController : ControllerBase
{
    private readonly IRelatorioService _service;

    public RelatoriosController(IRelatorioService service) => _service = service;

    /// <summary>Números do painel: total de alunos, ativos, pagamentos pendentes, faturamento do mês e plano mais escolhido.</summary>
    [Authorize(Roles = Perfis.AdminOuRecepcao)]
    [HttpGet("dashboard")]
    public async Task<ActionResult<DashboardDto>> Dashboard() => Ok(await _service.DashboardAsync());

    [Authorize(Roles = Perfis.Admin)]
    [HttpGet("inadimplentes")]
    public async Task<ActionResult<IEnumerable<InadimplenteDto>>> Inadimplentes()
        => Ok(await _service.InadimplentesAsync());

    [Authorize(Roles = Perfis.Admin)]
    [HttpGet("receita-mensal")]
    public async Task<ActionResult<IEnumerable<ReceitaMensalDto>>> ReceitaMensal()
        => Ok(await _service.ReceitaMensalAsync());

    [Authorize(Roles = Perfis.Admin)]
    [HttpGet("alunos-por-plano")]
    public async Task<ActionResult<IEnumerable<AlunosPorPlanoDto>>> AlunosPorPlano()
        => Ok(await _service.AlunosPorPlanoAsync());

    [Authorize(Roles = Perfis.Admin)]
    [HttpGet("frequencia-dia-semana")]
    public async Task<ActionResult<IEnumerable<FrequenciaDiaSemanaDto>>> FrequenciaPorDiaSemana()
        => Ok(await _service.FrequenciaPorDiaSemanaAsync());
}
