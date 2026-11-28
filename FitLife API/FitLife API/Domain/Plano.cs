namespace FitLife_API.Domain;

public class Plano
{
    public int Id { get; private set; }
    public string Nome { get; private set; } = string.Empty;
    public decimal Valor { get; private set; }
    public int DuracaoMeses { get; private set; }

    private Plano() { } // usado pelo Entity Framework

    public Plano(string nome, decimal valor, int duracaoMeses) => Definir(nome, valor, duracaoMeses);

    public void Atualizar(string nome, decimal valor, int duracaoMeses) => Definir(nome, valor, duracaoMeses);

    private void Definir(string nome, decimal valor, int duracaoMeses)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("O nome do plano é obrigatório.");
        if (valor < 0)
            throw new ArgumentException("O valor do plano não pode ser negativo.");
        if (duracaoMeses <= 0)
            throw new ArgumentException("A duração do plano deve ser de pelo menos 1 mês.");

        Nome = nome.Trim();
        Valor = valor;
        DuracaoMeses = duracaoMeses;
    }
}
