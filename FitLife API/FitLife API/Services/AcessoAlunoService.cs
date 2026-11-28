using FitLife_API.Data;
using FitLife_API.Domain;
using FitLife_API.Dtos;
using Microsoft.EntityFrameworkCore;

namespace FitLife_API.Services;

public interface IAcessoAlunoService
{
    Task<AcessoCriadoDto?> CriarAsync(int alunoId, string senha);
}

/// <summary>Cria o login (perfil Aluno) de um aluno já cadastrado.</summary>
public class AcessoAlunoService : IAcessoAlunoService
{
    private readonly GymHubContext _db;

    public AcessoAlunoService(GymHubContext db) => _db = db;

    public async Task<AcessoCriadoDto?> CriarAsync(int alunoId, string senha)
    {
        if (string.IsNullOrWhiteSpace(senha) || senha.Length < 8)
            throw new ArgumentException("A senha deve ter pelo menos 8 caracteres.");

        var aluno = await _db.Alunos.FirstOrDefaultAsync(a => a.Id == alunoId);
        if (aluno is null) return null;

        if (aluno.UsuarioId is not null)
            throw new RegraNegocioException("Este aluno já possui acesso.");
        if (await _db.Usuarios.AnyAsync(u => u.Email == aluno.Email))
            throw new RegraNegocioException("Já existe um usuário com este e-mail.");

        await using var transacao = await _db.Database.BeginTransactionAsync();

        var usuario = new Usuario(aluno.Email, BCrypt.Net.BCrypt.HashPassword(senha), Perfis.Aluno);
        _db.Usuarios.Add(usuario);
        await _db.SaveChangesAsync();

        aluno.VincularUsuario(usuario.Id);
        await _db.SaveChangesAsync();

        await transacao.CommitAsync();
        return new AcessoCriadoDto(usuario.Id, usuario.Email, usuario.Perfil);
    }
}
