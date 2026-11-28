namespace FitLife_API.Dtos;

// DataInicio é opcional: se não vier, usa a data de hoje.
public record MatriculaCreateDto(int AlunoId, int PlanoId, DateOnly? DataInicio);

public record MatriculaResponseDto(
    int Id, int AlunoId, string AlunoNome, int PlanoId, string PlanoNome,
    DateOnly DataInicio, DateOnly? DataFim, string Status);
