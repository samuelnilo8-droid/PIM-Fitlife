namespace FitLife_API.Dtos;

// DTO = objeto que trafega entre a API e quem a consome (web/mobile).
public record AlunoCreateDto(string Nome, string Cpf, string Email, string? Telefone, DateOnly DataNascimento);

public record AlunoUpdateDto(string Nome, string Cpf, string Email, string? Telefone, DateOnly DataNascimento);

public record AlunoResponseDto(int Id, string Nome, string Cpf, string Email, string? Telefone, DateOnly DataNascimento, bool Ativo);
