using FitLife_API.Data;
using FitLife_API.Domain;
using FitLife_API.Dtos;
using Microsoft.EntityFrameworkCore;

namespace FitLife_API.Services;

public interface IPlanoService
{
    Task<IReadOnlyList<PlanoResponseDto>> ListarAsync();
    Task<PlanoResponseDto?> ObterAsync(int id);
    Task<PlanoResponseDto> CriarAsync(PlanoCreateDto dto);
    Task<PlanoResponseDto?> AtualizarAsync(int id, PlanoUpdateDto dto);
    Task<bool> ExcluirAsync(int id);
}

public class PlanoService : IPlanoService
{
    private readonly GymHubContext _db;

    public PlanoService(GymHubContext db) => _db = db;

    public async Task<IReadOnlyList<PlanoResponseDto>> ListarAsync()
    {
        var planos = await _db.Planos.AsNoTracking().OrderBy(p => p.DuracaoMeses).ToListAsync();
        return planos.Select(Mapear).ToList();
    }

    public async Task<PlanoResponseDto?> ObterAsync(int id)
    {
        var plano = await _db.Planos.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
        return plano is null ? null : Mapear(plano);
    }

    public async Task<PlanoResponseDto> CriarAsync(PlanoCreateDto dto)
    {
        var plano = new Plano(dto.Nome, dto.Valor, dto.DuracaoMeses);

        if (await _db.Planos.AnyAsync(p => p.Nome == plano.Nome))
            throw new RegraNegocioException("Já existe um plano com este nome.");

        _db.Planos.Add(plano);
        await _db.SaveChangesAsync();
        return Mapear(plano);
    }

    public async Task<PlanoResponseDto?> AtualizarAsync(int id, PlanoUpdateDto dto)
    {
        var plano = await _db.Planos.FirstOrDefaultAsync(p => p.Id == id);
        if (plano is null) return null;

        plano.Atualizar(dto.Nome, dto.Valor, dto.DuracaoMeses);

        if (await _db.Planos.AnyAsync(p => p.Id != id && p.Nome == plano.Nome))
            throw new RegraNegocioException("Já existe outro plano com este nome.");

        await _db.SaveChangesAsync();
        return Mapear(plano);
    }

    public async Task<bool> ExcluirAsync(int id)
    {
        var plano = await _db.Planos.FirstOrDefaultAsync(p => p.Id == id);
        if (plano is null) return false;

        if (await _db.Matriculas.AnyAsync(m => m.PlanoId == id))
            throw new RegraNegocioException("Este plano possui matrículas e não pode ser excluído.");

        _db.Planos.Remove(plano);
        await _db.SaveChangesAsync();
        return true;
    }

    private static PlanoResponseDto Mapear(Plano p) => new(p.Id, p.Nome, p.Valor, p.DuracaoMeses);
}
