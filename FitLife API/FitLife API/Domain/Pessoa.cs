namespace FitLife_API.Domain;

/// <summary>
/// Classe base (abstrata) para quem é pessoa no sistema.
/// Conceitos de POO: ABSTRAÇÃO (classe abstrata), ENCAPSULAMENTO (set protegido + validação),
/// HERANÇA (Aluno herda desta classe) e POLIMORFISMO (Descricao() é sobrescrito).
/// </summary>
public abstract class Pessoa
{
    public int Id { get; protected set; }
    public string Nome { get; protected set; } = string.Empty;
    public string Cpf { get; protected set; } = string.Empty;
    public string Email { get; protected set; } = string.Empty;
    public string? Telefone { get; protected set; }

    protected Pessoa() { } // usado pelo Entity Framework ao ler do banco

    protected Pessoa(string nome, string cpf, string email, string? telefone)
    {
        DefinirDadosBasicos(nome, cpf, email, telefone);
    }

    protected void DefinirDadosBasicos(string nome, string cpf, string email, string? telefone)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("O nome é obrigatório.");

        var cpfLimpo = new string((cpf ?? string.Empty).Where(char.IsDigit).ToArray());
        if (cpfLimpo.Length != 11)
            throw new ArgumentException("O CPF deve ter 11 dígitos.");

        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            throw new ArgumentException("E-mail inválido.");

        Nome = nome.Trim();
        Cpf = cpfLimpo;
        Email = email.Trim().ToLowerInvariant();
        Telefone = string.IsNullOrWhiteSpace(telefone) ? null : telefone.Trim();
    }

    public abstract string Descricao();
}
