using System.Linq.Expressions;
using FitLife_API.Data;
using FitLife_API.Domain;
using FitLife_API.Dtos;
using Microsoft.EntityFrameworkCore;

namespace FitLife_API.Services;

public interface IPagamentoService
{
    Task<IReadOnlyList<PagamentoResponseDto>> ListarAsync(string? status, int? alunoId, int? matriculaId);
    Task<PagamentoResponseDto?> ObterAsync(int id);
    Task<PagamentoResponseDto> CriarAsync(PagamentoCreateDto dto);
    Task<PagamentoResponseDto?> PagarAsync(int id, PagamentoPagarDto dto);
    Task<PagamentoResponseDto?> CancelarAsync(int id);
}

public class PagamentoService : IPagamentoService
{
    private readonly GymHubContext _db;

    public PagamentoService(GymHubContext db) => _db = db;

    private static readonly Expression<Func<Pagamento, PagamentoResponseDto>> Projecao = p =>
        new PagamentoResponseDto(p.Id, p.MatriculaId, p.Matricula!.Aluno!.Nome, p.Matricula.Plano!.Nome,
                                 p.Valor, p.Vencimento, p.PagoEm, p.Status);

    public async Task<IReadOnlyList<PagamentoResponseDto>> ListarAsync(string? status, int? alunoId, int? matriculaId)
    {
        IQueryable<Pagamento> consulta = _db.Pagamentos.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(status))
            consulta = consulta.Where(p => p.Status == status);
        if (alunoId.HasValue)
            consulta = consulta.Where(p => p.Matricula!.AlunoId == alunoId.Value);
        if (matriculaId.HasValue)
            consulta = consulta.Where(p => p.MatriculaId == matriculaId.Value);

        return await consulta.OrderByDescending(p => p.Vencimento).Select(Projecao).ToListAsync();
    }

    public async Task<PagamentoResponseDto?> ObterAsync(int id)
        => await _db.Pagamentos.AsNoTracking().Where(p => p.Id == id).Select(Projecao).FirstOrDefaultAsync();

    public async Task<PagamentoResponseDto> CriarAsync(PagamentoCreateDto dto)
    {
        var matricula = await _db.Matriculas.Include(m => m.Plano)
            .FirstOrDefaultAsync(m => m.Id == dto.MatriculaId)
            ?? throw new RegraNegocioException("Matrícula não encontrada.");

        if (matricula.Status != Matricula.Ativa)
            throw new RegraNegocioException("Só é possível gerar cobrança para matrícula ativa.");

        var valor = dto.Valor ?? matricula.Plano!.Valor;
        var pagamento = new Pagamento(matricula.Id, valor, dto.Vencimento);

        _db.Pagamentos.Add(pagamento);
        await _db.SaveChangesAsync();
        return (await ObterAsync(pagamento.Id))!;
    }

    public async Task<PagamentoResponseDto?> PagarAsync(int id, PagamentoPagarDto dto)
    {
        var pagamento = await _db.Pagamentos.FirstOrDefaultAsync(p => p.Id == id);
        if (pagamento is null) return null;

        pagamento.RegistrarPagamento(dto.PagoEm);
        await _db.SaveChangesAsync();
        return await ObterAsync(id);
    }

    public async Task<PagamentoResponseDto?> CancelarAsync(int id)
    {
        var pagamento = await _db.Pagamentos.FirstOrDefaultAsync(p => p.Id == id);
        if (pagamento is null) return null;

        pagamento.Cancelar();
        await _db.SaveChangesAsync();
        return await ObterAsync(id);
    }
}
