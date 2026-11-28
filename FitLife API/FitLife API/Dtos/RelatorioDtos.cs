namespace FitLife_API.Dtos;

public record DashboardDto(
    int TotalAlunos, int AlunosAtivos, int PagamentosPendentes,
    decimal FaturamentoMensal, string? PlanoMaisEscolhido);

// As classes abaixo leem as VIEWS do banco; os nomes das propriedades batem com as colunas.
public class InadimplenteDto
{
    public int AlunoId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Telefone { get; set; }
    public int PagamentoId { get; set; }
    public DateOnly Vencimento { get; set; }
    public decimal Valor { get; set; }
    public int DiasEmAtraso { get; set; }
}

public class ReceitaMensalDto
{
    public int Ano { get; set; }
    public int Mes { get; set; }
    public int QtdPagamentos { get; set; }
    public decimal ReceitaRecebida { get; set; }
}

public class AlunosPorPlanoDto
{
    public string Plano { get; set; } = string.Empty;
    public int AlunosAtivos { get; set; }
}

public class FrequenciaDiaSemanaDto
{
    public int DiaSemana { get; set; }
    public string NomeDia { get; set; } = string.Empty;
    public int TotalCheckins { get; set; }
}
