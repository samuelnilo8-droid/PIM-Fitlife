using System.Linq.Expressions;
using FitLife_API.Data;
using FitLife_API.Domain;
using FitLife_API.Dtos;
using Microsoft.EntityFrameworkCore;

namespace FitLife_API.Services;

public interface IFrequenciaService
{
    Task<FrequenciaResponseDto> CheckinAsync(int alunoId);
    Task<IReadOnlyList<FrequenciaResponseDto>> ListarAsync(int? alunoId);
}

public class FrequenciaService : IFrequenciaService
{
    private readonly GymHubContext _db;

    public FrequenciaService(GymHubContext db) => _db = db;

    private static readonly Expression<Func<Frequencia, FrequenciaResponseDto>> Projecao = f =>
        new FrequenciaResponseDto(f.Id, f.AlunoId, f.Aluno!.Nome, f.DataHora);

    /// <summary>RN01: só registra frequência de aluno ativo com matrícula ativa
    /// (mesma regra da procedure sp_RegistrarCheckin do banco).</summary>
    public async Task<FrequenciaResponseDto> CheckinAsync(int alunoId)
    {
        var aluno = await _db.Alunos.AsNoTracking().FirstOrDefaultAsync(a => a.Id == alunoId);
        if (aluno is null || !aluno.Ativo)
            throw new RegraNegocioException("Aluno inexistente ou inativo.");

        if (!await _db.Matriculas.AnyAsync(m => m.AlunoId == alunoId && m.Status == Matricula.Ativa))
            throw new RegraNegocioException("Aluno sem matrícula ativa. Check-in não permitido (RN01).");

        var frequencia = new Frequencia(alunoId);
        _db.Frequencias.Add(frequencia);
        await _db.SaveChangesAsync();

        return new FrequenciaResponseDto(frequencia.Id, aluno.Id, aluno.Nome, frequencia.DataHora);
    }

    public async Task<IReadOnlyList<FrequenciaResponseDto>> ListarAsync(int? alunoId)
    {
        IQueryable<Frequencia> consulta = _db.Frequencias.AsNoTracking();
        if (alunoId.HasValue)
            consulta = consulta.Where(f => f.AlunoId == alunoId.Value);

        return await consulta.OrderByDescending(f => f.DataHora).Take(200).Select(Projecao).ToListAsync();
    }
}
