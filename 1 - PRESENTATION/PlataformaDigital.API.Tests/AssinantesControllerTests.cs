using Microsoft.AspNetCore.Mvc;
using Moq;
using PlataformaDigital.API.Controllers;
using PlataformaDigital.API.Models.Requests;
using PlataformaDigital.Domain.Entities;
using PlataformaDigital.Domain.Enum;
using PlataformaDigital.Application.Interfaces;
using Xunit;

namespace PlataformaDigital.API.Tests;

public class AssinantesControllerTests
{
    private readonly Mock<IServicoAssinante> _servicoMock;
    private readonly AssinantesController _controller;

    public AssinantesControllerTests()
    {
        _servicoMock = new Mock<IServicoAssinante>();
        _controller = new AssinantesController(_servicoMock.Object);
    }

    [Fact]
    public async Task Criar_DadosValidos_Retorna201Created()
    {
        var request = new CriarAssinanteRequest(
            "João Silva",
            "joao@teste.com",
            DateTime.UtcNow.AddMonths(-1),
            1,
            29.90m);
        var assinanteCriado = new Assinante
        {
            Id = Guid.NewGuid(),
            NomeCompleto = request.NomeCompleto,
            Email = request.Email,
            DataInicioAssinatura = request.DataInicioAssinatura,
            Plano = PlanoAssinatura.Basico,
            ValorMensal = request.ValorMensal,
            Status = StatusAssinatura.Ativo
        };
        _servicoMock.Setup(x => x.CriarAsync(It.IsAny<Assinante>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(assinanteCriado);
        _servicoMock.Setup(x => x.CalcularTempoAssinaturaMeses(It.IsAny<DateTime>()))
            .Returns(1);

        var result = await _controller.Criar(request, CancellationToken.None);

        var createdResult = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(201, createdResult.StatusCode);
        Assert.NotNull(createdResult.Value);
    }

    [Fact]
    public async Task Criar_ArgumentException_Retorna400BadRequest()
    {
        var request = new CriarAssinanteRequest(
            "João",
            "email-invalido",
            DateTime.UtcNow.AddMonths(-1),
            1,
            29.90m);
        _servicoMock.Setup(x => x.CriarAsync(It.IsAny<Assinante>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new ArgumentException("E-mail inválido."));

        var result = await _controller.Criar(request, CancellationToken.None);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task Listar_Retorna200OK()
    {
        var assinantes = new List<Assinante>
        {
            new() { Id = Guid.NewGuid(), NomeCompleto = "João", Email = "joao@teste.com", Status = StatusAssinatura.Ativo }
        };
        _servicoMock.Setup(x => x.ListarAtivosAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(assinantes);
        _servicoMock.Setup(x => x.CalcularTempoAssinaturaMeses(It.IsAny<DateTime>()))
            .Returns(1);

        var result = await _controller.Listar(CancellationToken.None);

        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(200, okResult.StatusCode);
        Assert.NotNull(okResult.Value);
    }

    [Fact]
    public async Task ObterPorId_AssinanteEncontrado_Retorna200OK()
    {
        var id = Guid.NewGuid();
        var assinante = new Assinante
        {
            Id = id,
            NomeCompleto = "Maria",
            Email = "maria@teste.com",
            DataInicioAssinatura = DateTime.UtcNow.AddMonths(-1),
            Plano = PlanoAssinatura.Padrao,
            ValorMensal = 49.90m,
            Status = StatusAssinatura.Ativo
        };
        _servicoMock.Setup(x => x.ObterPorIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(assinante);
        _servicoMock.Setup(x => x.CalcularTempoAssinaturaMeses(It.IsAny<DateTime>()))
            .Returns(1);

        var result = await _controller.ObterPorId(id, CancellationToken.None);

        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(200, okResult.StatusCode);
    }

    [Fact]
    public async Task ObterPorId_AssinanteNaoEncontrado_Retorna404NotFound()
    {
        var id = Guid.NewGuid();
        _servicoMock.Setup(x => x.ObterPorIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Assinante?)null);

        var result = await _controller.ObterPorId(id, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Editar_AssinanteEncontrado_Retorna200OK()
    {
        var id = Guid.NewGuid();
        var request = new EditarAssinanteRequest(
            "João Atualizado",
            "joao@teste.com",
            DateTime.UtcNow.AddMonths(-2),
            2,
            49.90m);
        var assinanteEditado = new Assinante
        {
            Id = id,
            NomeCompleto = request.NomeCompleto,
            Email = request.Email,
            DataInicioAssinatura = request.DataInicioAssinatura,
            Plano = PlanoAssinatura.Padrao,
            ValorMensal = request.ValorMensal,
            Status = StatusAssinatura.Ativo
        };
        _servicoMock.Setup(x => x.EditarAsync(id, It.IsAny<Assinante>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(assinanteEditado);
        _servicoMock.Setup(x => x.CalcularTempoAssinaturaMeses(It.IsAny<DateTime>()))
            .Returns(2);

        var result = await _controller.Editar(id, request, CancellationToken.None);

        var okResult = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(200, okResult.StatusCode);
    }

    [Fact]
    public async Task Editar_AssinanteNaoEncontrado_Retorna404NotFound()
    {
        var id = Guid.NewGuid();
        var request = new EditarAssinanteRequest(
            "João",
            "joao@teste.com",
            DateTime.UtcNow.AddMonths(-1),
            1,
            29.90m);
        _servicoMock.Setup(x => x.EditarAsync(id, It.IsAny<Assinante>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Assinante?)null);

        var result = await _controller.Editar(id, request, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Desativar_Sucesso_Retorna204NoContent()
    {
        var id = Guid.NewGuid();
        _servicoMock.Setup(x => x.DesativarAsync(id, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var result = await _controller.Desativar(id, CancellationToken.None);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Desativar_AssinanteNaoEncontrado_Retorna400BadRequest()
    {
        var id = Guid.NewGuid();
        _servicoMock.Setup(x => x.DesativarAsync(id, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Assinante não encontrado ou já inativo."));

        var result = await _controller.Desativar(id, CancellationToken.None);

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task Excluir_Sucesso_Retorna204NoContent()
    {
        var id = Guid.NewGuid();
        _servicoMock.Setup(x => x.ExcluirAsync(id, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var result = await _controller.Excluir(id, CancellationToken.None);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Excluir_AssinanteNaoEncontrado_Retorna400BadRequest()
    {
        var id = Guid.NewGuid();
        _servicoMock.Setup(x => x.ExcluirAsync(id, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("Assinante não encontrado."));

        var result = await _controller.Excluir(id, CancellationToken.None);

        Assert.IsType<BadRequestObjectResult>(result);
    }
}
