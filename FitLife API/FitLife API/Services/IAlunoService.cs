using FitLife_API.Dtos;

namespace FitLife_API.Services;

public interface IAlunoService
{
    Task<IReadOnlyList<AlunoResponseDto>> ListarAsync(bool? ativo);
    Task<AlunoResponseDto?> ObterAsync(int id);
    Task<AlunoResponseDto> CriarAsync(AlunoCreateDto dto);
    Task<AlunoResponseDto?> AtualizarAsync(int id, AlunoUpdateDto dto);
    Task<bool> InativarAsync(int id);
}
