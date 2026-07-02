using Microsoft.AspNetCore.Mvc;
using SegurosAuto.Api.Dtos;
using SegurosAuto.Api.Services;

namespace SegurosAuto.Api.Controllers;

[ApiController]
[Route("api/apolices")]
[Produces("application/json")]
public class ApolicesController : ControllerBase
{
    private readonly IApoliceService _service;

    public ApolicesController(IApoliceService service)
    {
        _service = service;
    }

    /// <summary>Lista todas as apólices.</summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ApoliceResponse>>> Listar() =>
        Ok(await _service.ListarAsync());

    /// <summary>Lista as apólices ativas que vencem nos próximos 30 dias.</summary>
    [HttpGet("vencendo")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ApoliceResponse>>> ListarVencendo() =>
        Ok(await _service.ListarVencendoEmAteAsync(dias: 30));

    /// <summary>Busca uma apólice pelo id.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApoliceResponse>> ObterPorId(int id) =>
        Ok(await _service.ObterPorIdAsync(id));

    /// <summary>Registra uma nova apólice. O número é gerado automaticamente (SEG-YYYY-XXXX).</summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApoliceResponse>> Criar(ApoliceRequest request)
    {
        var apolice = await _service.CriarAsync(request);
        return CreatedAtAction(nameof(ObterPorId), new { id = apolice.Id }, apolice);
    }

    /// <summary>Atualiza os dados de uma apólice existente.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApoliceResponse>> Atualizar(int id, ApoliceRequest request) =>
        Ok(await _service.AtualizarAsync(id, request));

    /// <summary>Cancela uma apólice ativa.</summary>
    [HttpPatch("{id:int}/cancelar")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApoliceResponse>> Cancelar(int id) =>
        Ok(await _service.CancelarAsync(id));

    /// <summary>Exclui uma apólice.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remover(int id)
    {
        await _service.RemoverAsync(id);
        return NoContent();
    }
}
