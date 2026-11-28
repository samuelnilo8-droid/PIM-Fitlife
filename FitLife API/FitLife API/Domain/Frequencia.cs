namespace FitLife_API.Domain;

/// <summary>Registro de check-in (entrada) de um aluno na academia.</summary>
public class Frequencia
{
    public int Id { get; private set; }
    public int AlunoId { get; private set; }
    public DateTime DataHora { get; private set; }

    public Aluno? Aluno { get; private set; }

    private Frequencia() { } // usado pelo Entity Framework

    public Frequencia(int alunoId)
    {
        AlunoId = alunoId;
        DataHora = DateTime.UtcNow;
    }
}
