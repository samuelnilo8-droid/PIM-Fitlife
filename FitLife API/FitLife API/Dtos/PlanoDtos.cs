namespace FitLife_API.Dtos;

public record PlanoCreateDto(string Nome, decimal Valor, int DuracaoMeses);
public record PlanoUpdateDto(string Nome, decimal Valor, int DuracaoMeses);
public record PlanoResponseDto(int Id, string Nome, decimal Valor, int DuracaoMeses);
