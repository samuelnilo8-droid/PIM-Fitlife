using FitLife_API.Data;
using FitLife_API.Domain;
using FitLife_API.Dtos;
using Microsoft.EntityFrameworkCore;

namespace FitLife_API.Services;

public class AlunoService : IAlunoService
{
    private readonly GymHubContext _db;

    public AlunoService(GymHubContext db) => _db = db;

    public async Task<IReadOnlyList<AlunoResponseDto>> ListarAsync(bool? ativo)
    {
        IQueryable<Aluno> consulta = _db.Alunos.AsNoTracking();
        if (ativo.HasValue)
            consulta = consulta.Where(a => a.Ativo == ativo.Value);

        var alunos = await consulta.OrderBy(a => a.Nome).ToListAsync();
        return alunos.Select(Mapear).ToList();
    }

    public async Task<AlunoResponseDto?> ObterAsync(int id)
    {
        var aluno = await _db.Alunos.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id);
        return aluno is null ? null : Mapear(aluno);
    }

    public async Task<AlunoResponseDto> CriarAsync(AlunoCreateDto dto)
    {
        // o construtor valida os dados (lança ArgumentException se inválidos)
        var aluno = new Aluno(dto.Nome, dto.Cpf, dto.Email, dto.Telefone, dto.DataNascimento);

        // RN03: CPF e e-mail únicos
        if (await _db.Alunos.AnyAsync(a => a.Cpf == aluno.Cpf))
            throw new RegraNegocioException("Já existe um aluno com este CPF.");
        if (await _db.Alunos.AnyAsync(a => a.Email == aluno.Email))
            throw new RegraNegocioException("Já existe um aluno com este e-mail.");

        _db.Alunos.Add(aluno);
        await _db.SaveChangesAsync();
        return Mapear(aluno);
    }

    public async Task<AlunoResponseDto?> AtualizarAsync(int id, AlunoUpdateDto dto)
    {
        var aluno = await _db.Alunos.FirstOrDefaultAsync(a => a.Id == id);
        if (aluno is null) return null;

        aluno.Atualizar(dto.Nome, dto.Cpf, dto.Email, dto.Telefone, dto.DataNascimento);

        if (await _db.Alunos.AnyAsync(a => a.Id != id && a.Cpf == aluno.Cpf))
            throw new RegraNegocioException("Já existe outro aluno com este CPF.");
        if (await _db.Alunos.AnyAsync(a => a.Id != id && a.Email == aluno.Email))
            throw new RegraNegocioException("Já existe outro aluno com este e-mail.");

        await _db.SaveChangesAsync();
        return Mapear(aluno);
    }

    public async Task<bool> InativarAsync(int id)
    {
        var aluno = await _db.Alunos.FirstOrDefaultAsync(a => a.Id == id);
        if (aluno is null) return false;

        aluno.Inativar(); // RN04: exclusão lógica
        await _db.SaveChangesAsync();
        return true;
    }

    private static AlunoResponseDto Mapear(Aluno a) =>
        new(a.Id, a.Nome, a.Cpf, a.Email, a.Telefone, a.DataNascimento, a.Ativo);
}
