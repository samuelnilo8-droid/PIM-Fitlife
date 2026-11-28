namespace FitLife_API.Domain;

/// <summary>Cobrança de uma matrícula. Status: Pendente, Pago ou Cancelado.</summary>
public class Pagamento
{
    public const string Pendente = "Pendente";
    public const string Pago = "Pago";
    public const string Cancelado = "Cancelado";

    public int Id { get; private set; }
    public int MatriculaId { get; private set; }
    public decimal Valor { get; private set; }
    public DateOnly Vencimento { get; private set; }
    public DateOnly? PagoEm { get; private set; }
    public string Status { get; private set; } = Pendente;

    public Matricula? Matricula { get; private set; }

    private Pagamento() { } // usado pelo Entity Framework

    public Pagamento(int matriculaId, decimal valor, DateOnly vencimento)
    {
        if (valor < 0)
            throw new ArgumentException("O valor do pagamento não pode ser negativo.");

        MatriculaId = matriculaId;
        Valor = valor;
        Vencimento = vencimento;
        Status = Pendente;
    }

    public void RegistrarPagamento(DateOnly? pagoEm)
    {
        if (Status != Pendente)
            throw new RegraNegocioException("Apenas pagamentos pendentes podem ser marcados como pagos.");
        PagoEm = pagoEm ?? DateOnly.FromDateTime(DateTime.Today);
        Status = Pago;
    }

    public void Cancelar()
    {
        if (Status != Pendente)
            throw new RegraNegocioException("Apenas pagamentos pendentes podem ser cancelados.");
        Status = Cancelado;
    }
}
