using System.Security.Claims;
using FitLife_API.Data;
using FitLife_API.Dtos;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace FitLife_API.Services;

public interface IAuthService
{
    Task<LoginResponseDto?> LoginAsync(LoginDto dto);
}

public class AuthService : IAuthService
{
    private readonly GymHubContext _db;
    private readonly IConfiguration _config;

    public AuthService(GymHubContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    public async Task<LoginResponseDto?> LoginAsync(LoginDto dto)
    {
        var email = (dto.Email ?? string.Empty).Trim().ToLowerInvariant();
        var usuario = await _db.Usuarios.AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email == email && u.Ativo);
        if (usuario is null) return null;

        if (!SenhaConfere(dto.Senha, usuario.SenhaHash)) return null;

        var expira = DateTime.UtcNow.AddMinutes(_config.GetValue("Jwt:ExpiraMinutos", 120));
        var chave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));

        var descritor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim("sub", usuario.Id.ToString()),
                new Claim("email", usuario.Email),
                new Claim("role", usuario.Perfil)
            }),
            Issuer = _config["Jwt:Issuer"],
            Audience = _config["Jwt:Audience"],
            Expires = expira,
            SigningCredentials = new SigningCredentials(chave, SecurityAlgorithms.HmacSha256)
        };

        var token = new JsonWebTokenHandler().CreateToken(descritor);
        return new LoginResponseDto(token, usuario.Email, usuario.Perfil, expira);
    }

    private static bool SenhaConfere(string? senha, string hash)
    {
        if (string.IsNullOrEmpty(senha)) return false;
        try { return BCrypt.Net.BCrypt.Verify(senha, hash); }
        catch { return false; } // hash inválido (ex.: marcador do script SQL)
    }
}
