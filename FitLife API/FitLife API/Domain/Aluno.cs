namespace FitLife_API.Domain;

public class Aluno : Pessoa
{
    public int? UsuarioId { get; private set; }
    public DateOnly DataNascimento { get; private set; }
    public bool Ativo { get; private set; }
    public DateTime CriadoEm { get; private set; }

    private Aluno() { } // usado pelo Entity Framework

    public Aluno(string nome, string cpf, string email, string? telefone, DateOnly dataNascimento)
        : base(nome, cpf, email, telefone)
    {
        ValidarNascimento(dataNascimento);
        DataNascimento = dataNascimento;
        Ativo = true;
        CriadoEm = DateTime.UtcNow;
    }

    public void Atualizar(string nome, string cpf, string email, string? telefone, DateOnly dataNascimento)
    {
        DefinirDadosBasicos(nome, cpf, email, telefone);
        ValidarNascimento(dataNascimento);
        DataNascimento = dataNascimento;
    }

    /// <summary>Liga o aluno ao seu usuário de login (perfil Aluno).</summary>
    public void VincularUsuario(int usuarioId)
    {
        if (UsuarioId is not null)
            throw new RegraNegocioException("Este aluno já possui acesso.");
        UsuarioId = usuarioId;
    }

    // RN04: a exclusão é lógica, para preservar o histórico financeiro
    public void Inativar() => Ativo = false;
    public void Reativar() => Ativo = true;

    public override string Descricao() => $"Aluno: {Nome} ({(Ativo ? "ativo" : "inativo")})";

    private static void ValidarNascimento(DateOnly data)
    {
        if (data >= DateOnly.FromDateTime(DateTime.Today))
            throw new ArgumentException("A data de nascimento deve ser anterior a hoje.");
    }
}
