namespace FitLife_API.Domain;

/// <summary>Usuário do sistema (login). Perfil: Admin, Recepcao ou Aluno.</summary>
public class Usuario
{
    public int Id { get; private set; }
    public string Email { get; private set; } = string.Empty;
    public string SenhaHash { get; private set; } = string.Empty;
    public string Perfil { get; private set; } = string.Empty;
    public bool Ativo { get; private set; }

    private Usuario() { } // usado pelo Entity Framework

    public Usuario(string email, string senhaHash, string perfil)
    {
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            throw new ArgumentException("E-mail inválido.");
        if (perfil is not (Perfis.Admin or Perfis.Recepcao or Perfis.Aluno))
            throw new ArgumentException("Perfil inválido.");

        Email = email.Trim().ToLowerInvariant();
        SenhaHash = senhaHash;
        Perfil = perfil;
        Ativo = true;
    }

    public void DefinirSenhaHash(string hash) => SenhaHash = hash;
}
