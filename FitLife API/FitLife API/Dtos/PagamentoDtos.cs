namespace FitLife_API.Dtos;

// Valor é opcional: se não vier, usa o valor do plano da matrícula.
public record PagamentoCreateDto(int MatriculaId, decimal? Valor, DateOnly Vencimento);

// PagoEm é opcional: se não vier, usa a data de hoje.
public record PagamentoPagarDto(DateOnly? PagoEm);

public record PagamentoResponseDto(
    int Id, int MatriculaId, string AlunoNome, string PlanoNome,
    decimal Valor, DateOnly Vencimento, DateOnly? PagoEm, string Status);
