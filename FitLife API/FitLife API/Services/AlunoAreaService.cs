using FitLife_API.Data;
using FitLife_API.Domain;
using FitLife_API.Dtos;
using Microsoft.EntityFrameworkCore;

namespace FitLife_API.Services;

public interface IAlunoAreaService
{
    Task<MeuResumoDto?> ResumoAsync(int usuarioId);
    Task<FrequenciaResponseDto?> CheckinAsync(int usuarioId);
}

/// <summary>Área do aluno: devolve SOMENTE os dados do aluno ligado ao usuário logado.</summary>
public class AlunoAreaService : IAlunoAreaService
{
    private readonly GymHubContext _db;
    private readonly IFrequenciaService _frequencias;

    public AlunoAreaService(GymHubContext db, IFrequenciaService frequencias)
    {
        _db = db;
        _frequencias = frequencias;
    }

    private Task<Aluno?> AlunoDoUsuarioAsync(int usuarioId) =>
        _db.Alunos.AsNoTracking().FirstOrDefaultAsync(a => a.UsuarioId == usuarioId);

    public async Task<MeuResumoDto?> ResumoAsync(int usuarioId)
    {
        var aluno = await AlunoDoUsuarioAsync(usuarioId);
        if (aluno is null) return null;

        var hoje = DateOnly.FromDateTime(DateTime.Today);
        var agora = DateTime.UtcNow;
        var inicioMes = new DateTime(agora.Year, agora.Month, 1);

        var plano = await _db.Matriculas.AsNoTracking()
            .Where(m => m.AlunoId == aluno.Id && m.Status == Matricula.Ativa)
            .OrderByDescending(m => m.DataInicio)
            .Select(m => new MeuPlanoDto(m.Plano!.Nome, m.Plano!.Valor, m.DataInicio, m.DataFim, m.Status))
            .FirstOrDefaultAsync();

        var pagamentos = await _db.Pagamentos.AsNoTracking()
            .Where(p => p.Matricula!.AlunoId == aluno.Id)
            .OrderByDescending(p => p.Vencimento)
            .Take(12)
            .ToListAsync();

        var frequencias = await _db.Frequencias.AsNoTracking()
            .Where(f => f.AlunoId == aluno.Id)
            .OrderByDescending(f => f.DataHora)
            .Take(30)
            .ToListAsync();

        var checkinsNoMes = await _db.Frequencias
            .CountAsync(f => f.AlunoId == aluno.Id && f.DataHora >= inicioMes);

        var emAtraso = await _db.Pagamentos
            .CountAsync(p => p.Matricula!.AlunoId == aluno.Id
                          && p.Status == Pagamento.Pendente
                          && p.Vencimento < hoje);

        var listaPagamentos = pagamentos
            .Select(p => new MeuPagamentoDto(p.Id, p.Valor, p.Vencimento, p.PagoEm, p.Status,
                                             p.Status == Pagamento.Pendente && p.Vencimento < hoje))
            .ToList();

        var listaFrequencias = frequencias
            .Select(f => new MinhaFrequenciaDto(f.Id, f.DataHora))
            .ToList();

        return new MeuResumoDto(aluno.Id, aluno.Nome, aluno.Email, plano,
                                listaPagamentos, listaFrequencias, checkinsNoMes, emAtraso);
    }

    public async Task<FrequenciaResponseDto?> CheckinAsync(int usuarioId)
    {
        var aluno = await AlunoDoUsuarioAsync(usuarioId);
        if (aluno is null) return null;

        // reaproveita a regra RN01 já implementada no serviço de frequência
        return await _frequencias.CheckinAsync(aluno.Id);
    }
}
