namespace FitLife_API.Domain;

/// <summary>Violação de uma regra de negócio (ex.: RN03 - CPF e e-mail únicos).</summary>
public class RegraNegocioException : Exception
{
    public RegraNegocioException(string mensagem) : base(mensagem) { }
}
