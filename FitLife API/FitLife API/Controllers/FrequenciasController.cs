using FitLife_API.Dtos;
using FitLife_API.Services;
using FitLife_API.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FitLife_API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = Perfis.AdminOuRecepcao)]
public class FrequenciasController : ControllerBase
{
    private readonly IFrequenciaService _service;

    public FrequenciasController(IFrequenciaService service) => _service = service;

    /// <summary>Registra a entrada do aluno (RN01: aluno ativo e com matrícula ativa).</summary>
    [HttpPost("checkin")]
    public async Task<ActionResult<FrequenciaResponseDto>> Checkin(CheckinDto dto)
        => StatusCode(StatusCodes.Status201Created, await _service.CheckinAsync(dto.AlunoId));

    /// <summary>Lista os últimos check-ins. Filtro opcional: ?alunoId=1</summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<FrequenciaResponseDto>>> Listar([FromQuery] int? alunoId)
        => Ok(await _service.ListarAsync(alunoId));
}
