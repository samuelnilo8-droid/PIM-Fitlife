namespace FitLife_API.Dtos;

public record LoginDto(string Email, string Senha);
public record LoginResponseDto(string Token, string Email, string Perfil, DateTime ExpiraEm);
