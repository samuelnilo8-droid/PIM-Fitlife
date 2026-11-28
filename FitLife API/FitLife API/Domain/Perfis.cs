namespace FitLife_API.Domain;

/// <summary>Perfis de acesso do sistema (iguais aos aceitos pela tabela Usuarios).</summary>
public static class Perfis
{
    public const string Admin = "Admin";
    public const string Recepcao = "Recepcao";
    public const string Aluno = "Aluno";
    public const string AdminOuRecepcao = "Admin,Recepcao";
}
