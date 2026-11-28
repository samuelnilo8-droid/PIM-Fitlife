using FitLife_API.Data;
using FitLife_API.Domain;
using FitLife_API.Dtos;
using Microsoft.EntityFrameworkCore;

namespace FitLife_API.Services;

public interface IRelatorioService
{
    Task<DashboardDto> DashboardAsync();
    Task<IReadOnlyList<InadimplenteDto>> InadimplentesAsync();
    Task<IReadOnlyList<ReceitaMensalDto>> ReceitaMensalAsync();
    Task<IReadOnlyList<AlunosPorPlanoDto>> AlunosPorPlanoAsync();
    Task<IReadOnlyList<FrequenciaDiaSemanaDto>> FrequenciaPorDiaSemanaAsync();
}

public class RelatorioService : IRelatorioService
{
    private readonly GymHubContext _db;

    public RelatorioService(GymHubContext db) => _db = db;

    public async Task<DashboardDto> DashboardAsync()
    {
        var hoje = DateOnly.FromDateTime(DateTime.Today);
        var inicioMes = new DateOnly(hoje.Year, hoje.Month, 1);
        var inicioProximoMes = inicioMes.AddMonths(1);

        var total = await _db.Alunos.CountAsync();
        var ativos = await _db.Alunos.CountAsync(a => a.Ativo);
        var pendentes = await _db.Pagamentos.CountAsync(p => p.Status == Pagamento.Pendente);

        var faturamento = await _db.Pagamentos
            .Where(p => p.Status == Pagamento.Pago && p.PagoEm >= inicioMes && p.PagoEm < inicioProximoMes)
            .SumAsync(p => (decimal?)p.Valor) ?? 0m;

        var planoMaisEscolhido = await _db.Matriculas
            .Where(m => m.Status == Matricula.Ativa)
            .GroupBy(m => m.Plano!.Nome)
            .OrderByDescending(g => g.Count())
            .Select(g => g.Key)
            .FirstOrDefaultAsync();

        return new DashboardDto(total, ativos, pendentes, faturamento, planoMaisEscolhido);
    }

    // Os relatórios abaixo reaproveitam as VIEWS criadas no script do banco.
    public async Task<IReadOnlyList<InadimplenteDto>> InadimplentesAsync()
        => await _db.Database.SqlQueryRaw<InadimplenteDto>("SELECT * FROM vw_Inadimplentes")
            .OrderByDescending(x => x.DiasEmAtraso).ToListAsync();

    public async Task<IReadOnlyList<ReceitaMensalDto>> ReceitaMensalAsync()
        => await _db.Database.SqlQueryRaw<ReceitaMensalDto>("SELECT * FROM vw_ReceitaMensal")
            .OrderBy(x => x.Ano).ThenBy(x => x.Mes).ToListAsync();

    public async Task<IReadOnlyList<AlunosPorPlanoDto>> AlunosPorPlanoAsync()
        => await _db.Database.SqlQueryRaw<AlunosPorPlanoDto>("SELECT * FROM vw_AlunosPorPlano")
            .OrderByDescending(x => x.AlunosAtivos).ToListAsync();

    public async Task<IReadOnlyList<FrequenciaDiaSemanaDto>> FrequenciaPorDiaSemanaAsync()
        => await _db.Database.SqlQueryRaw<FrequenciaDiaSemanaDto>("SELECT * FROM vw_FrequenciaPorDiaSemana")
            .OrderBy(x => x.DiaSemana).ToListAsync();
}
