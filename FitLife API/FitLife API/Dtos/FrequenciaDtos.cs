namespace FitLife_API.Dtos;

public record CheckinDto(int AlunoId);
public record FrequenciaResponseDto(int Id, int AlunoId, string AlunoNome, DateTime DataHora);
