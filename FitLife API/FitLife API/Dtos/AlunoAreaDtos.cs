namespace FitLife_API.Dtos;

// Criação do login do aluno (feita pelo Admin)
public record AcessoAlunoDto(string Senha);
public record AcessoCriadoDto(int UsuarioId, string Email, string Perfil);

// Área do aluno (/api/me)
public record MeuPlanoDto(string Plano, decimal Valor, DateOnly Inicio, DateOnly? Fim, string Status);

public record MeuPagamentoDto(int Id, decimal Valor, DateOnly Vencimento, DateOnly? PagoEm, string Status, bool EmAtraso);

public record MinhaFrequenciaDto(int Id, DateTime DataHora);

public record MeuResumoDto(
    int AlunoId, string Nome, string Email,
    MeuPlanoDto? Plano,
    IReadOnlyList<MeuPagamentoDto> Pagamentos,
    IReadOnlyList<MinhaFrequenciaDto> Frequencias,
    int CheckinsNoMes,
    int PagamentosEmAtraso);
