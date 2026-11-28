using System.Linq.Expressions;
using FitLife_API.Data;
using FitLife_API.Domain;
using FitLife_API.Dtos;
using Microsoft.EntityFrameworkCore;

namespace FitLife_API.Services;

public interface IMatriculaService
{
    Task<IReadOnlyList<MatriculaResponseDto>> ListarAsync(int? alunoId, string? status);
    Task<MatriculaResponseDto?> ObterAsync(int id);
    Task<MatriculaResponseDto> CriarAsync(MatriculaCreateDto dto);
    Task<MatriculaResponseDto?> CancelarAsync(int id);
}

public class MatriculaService : IMatriculaService
{
    private readonly GymHubContext _db;

    public MatriculaService(GymHubContext db) => _db = db;

    private static readonly Expression<Func<Matricula, MatriculaResponseDto>> Projecao = m =>
        new MatriculaResponseDto(m.Id, m.AlunoId, m.Aluno!.Nome, m.PlanoId, m.Plano!.Nome,
                                 m.DataInicio, m.DataFim, m.Status);

    public async Task<IReadOnlyList<MatriculaResponseDto>> ListarAsync(int? alunoId, string? status)
    {
        IQueryable<Matricula> consulta = _db.Matriculas.AsNoTracking();
        if (alunoId.HasValue)
            consulta = consulta.Where(m => m.AlunoId == alunoId.Value);
        if (!string.IsNullOrWhiteSpace(status))
            consulta = consulta.Where(m => m.Status == status);

        return await consulta.OrderByDescending(m => m.DataInicio).Select(Projecao).ToListAsync();
    }

    public async Task<MatriculaResponseDto?> ObterAsync(int id)
        => await _db.Matriculas.AsNoTracking().Where(m => m.Id == id).Select(Projecao).FirstOrDefaultAsync();

    public async Task<MatriculaResponseDto> CriarAsync(MatriculaCreateDto dto)
    {
        var aluno = await _db.Alunos.AsNoTracking().FirstOrDefaultAsync(a => a.Id == dto.AlunoId);
        if (aluno is null || !aluno.Ativo)
            throw new RegraNegocioException("Aluno inexistente ou inativo.");

        var plano = await _db.Planos.FirstOrDefaultAsync(p => p.Id == dto.PlanoId)
            ?? throw new RegraNegocioException("Plano não encontrado.");

        if (await _db.Matriculas.AnyAsync(m => m.AlunoId == aluno.Id && m.Status == Matricula.Ativa))
            throw new RegraNegocioException("O aluno já possui uma matrícula ativa.");

        var inicio = dto.DataInicio ?? DateOnly.FromDateTime(DateTime.Today);

        // matrícula + primeira cobrança na mesma transação (ou grava as duas, ou nenhuma)
        await using var transacao = await _db.Database.BeginTransactionAsync();

        var matricula = new Matricula(aluno.Id, plano, inicio);
        _db.Matriculas.Add(matricula);
        await _db.SaveChangesAsync();

        _db.Pagamentos.Add(new Pagamento(matricula.Id, plano.Valor, inicio));
        await _db.SaveChangesAsync();

        await transacao.CommitAsync();
        return (await ObterAsync(matricula.Id))!;
    }

    public async Task<MatriculaResponseDto?> CancelarAsync(int id)
    {
        var matricula = await _db.Matriculas.FirstOrDefaultAsync(m => m.Id == id);
        if (matricula is null) return null;

        matricula.Cancelar();

        // as cobranças ainda pendentes também são canceladas
        var pendentes = await _db.Pagamentos
            .Where(p => p.MatriculaId == id && p.Status == Pagamento.Pendente)
            .ToListAsync();
        foreach (var pagamento in pendentes)
            pagamento.Cancelar();

        await _db.SaveChangesAsync();
        return await ObterAsync(id);
    }
}
