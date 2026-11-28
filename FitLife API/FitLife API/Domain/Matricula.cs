namespace FitLife_API.Domain;

/// <summary>Liga um aluno a um plano. Status: Ativa, Cancelada ou Encerrada.</summary>
public class Matricula
{
    public const string Ativa = "Ativa";
    public const string Cancelada = "Cancelada";
    public const string Encerrada = "Encerrada";

    public int Id { get; private set; }
    public int AlunoId { get; private set; }
    public int PlanoId { get; private set; }
    public DateOnly DataInicio { get; private set; }
    public DateOnly? DataFim { get; private set; }
    public string Status { get; private set; } = Ativa;

    public Aluno? Aluno { get; private set; }
    public Plano? Plano { get; private set; }

    private Matricula() { } // usado pelo Entity Framework

    public Matricula(int alunoId, Plano plano, DateOnly dataInicio)
    {
        AlunoId = alunoId;
        PlanoId = plano.Id;
        DataInicio = dataInicio;
        DataFim = dataInicio.AddMonths(plano.DuracaoMeses);
        Status = Ativa;
    }

    public void Cancelar()
    {
        if (Status != Ativa)
            throw new RegraNegocioException("Só é possível cancelar uma matrícula ativa.");
        Status = Cancelada;
    }
}
