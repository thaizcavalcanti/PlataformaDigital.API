using Microsoft.AspNetCore.Mvc;
using PlataformaDigital.API.Models.Requests;
using PlataformaDigital.API.Models.Responses;
using PlataformaDigital.Domain.Entities;
using PlataformaDigital.Domain.Enum;
using PlataformaDigital.Application.Interfaces;

namespace PlataformaDigital.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AssinantesController : ControllerBase
{
    private readonly IServicoAssinante _servicoAssinante;

    public AssinantesController(IServicoAssinante servicoAssinante)
    {
        _servicoAssinante = servicoAssinante;
    }

    [HttpPost]
    [ProducesResponseType(typeof(AssinanteRespostaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Criar([FromBody] CriarAssinanteRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var assinante = new Assinante
            {
                NomeCompleto = request.NomeCompleto,
                Email = request.Email,
                DataInicioAssinatura = request.DataInicioAssinatura,
                Plano = (PlanoAssinatura)request.Plano,
                ValorMensal = request.ValorMensal
            };
            var criado = await _servicoAssinante.CriarAsync(assinante, cancellationToken);
            var dto = MapearParaDto(criado);
            return CreatedAtAction(nameof(ObterPorId), new { id = criado.Id }, dto);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<AssinanteRespostaDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar(CancellationToken cancellationToken)
    {
        var assinantes = await _servicoAssinante.ListarAtivosAsync(cancellationToken);
        var dtos = assinantes.Select(MapearParaDto);
        return Ok(dtos);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(AssinanteRespostaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObterPorId(Guid id, CancellationToken cancellationToken)
    {
        var assinante = await _servicoAssinante.ObterPorIdAsync(id, cancellationToken);
        if (assinante == null)
            return NotFound();
        return Ok(MapearParaDto(assinante));
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(AssinanteRespostaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Editar(Guid id, [FromBody] EditarAssinanteRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var assinante = new Assinante
            {
                NomeCompleto = request.NomeCompleto,
                Email = request.Email,
                DataInicioAssinatura = request.DataInicioAssinatura,
                Plano = (PlanoAssinatura)request.Plano,
                ValorMensal = request.ValorMensal
            };
            var editado = await _servicoAssinante.EditarAsync(id, assinante, cancellationToken);
            if (editado == null)
                return NotFound();
            return Ok(MapearParaDto(editado));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    [HttpPatch("{id:guid}/desativar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Desativar(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            await _servicoAssinante.DesativarAsync(id, cancellationToken);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Excluir(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            await _servicoAssinante.ExcluirAsync(id, cancellationToken);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    private AssinanteRespostaDto MapearParaDto(Assinante assinante)
    {
        var tempoMeses = _servicoAssinante.CalcularTempoAssinaturaMeses(assinante.DataInicioAssinatura);
        return new AssinanteRespostaDto(
            assinante.Id,
            assinante.NomeCompleto,
            assinante.Email,
            assinante.DataInicioAssinatura,
            (int)assinante.Plano,
            assinante.ValorMensal,
            (int)assinante.Status,
            tempoMeses);
    }
}
