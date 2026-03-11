using Moq;
using PlataformaDigital.Domain.Entities;
using PlataformaDigital.Domain.Enum;
using PlataformaDigital.Domain.Interfaces.Repositories;
using PlataformaDigital.Application.Services;
using Xunit;

namespace PlataformaDigital.Application.Tests;

public class ServicoAssinanteTests
{
    private readonly Mock<IRepositorioAssinante> _repositorioMock;
    private readonly ServicoAssinante _servico;

    public ServicoAssinanteTests()
    {
        _repositorioMock = new Mock<IRepositorioAssinante>();
        _servico = new ServicoAssinante(_repositorioMock.Object);
    }

    [Fact]
    public void CalcularTempoAssinaturaMeses_DataNoPassado_RetornaMesesMaiorOuIgualUm()
    {
        var dataInicio = DateTime.UtcNow.AddMonths(-5);
        var resultado = _servico.CalcularTempoAssinaturaMeses(dataInicio);
        Assert.True(resultado >= 1);
    }

    [Fact]
    public void CalcularTempoAssinaturaMeses_DataUmMesAtras_RetornaPeloMenosUm()
    {
        var dataInicio = DateTime.UtcNow.AddMonths(-1);
        var resultado = _servico.CalcularTempoAssinaturaMeses(dataInicio);
        Assert.True(resultado >= 1);
    }

    [Fact]
    public async Task CriarAsync_EmailDuplicado_LancaInvalidOperationException()
    {
        var assinante = new Assinante
        {
            NomeCompleto = "João Silva",
            Email = "joao@teste.com",
            DataInicioAssinatura = DateTime.UtcNow.AddMonths(-1),
            Plano = PlanoAssinatura.Basico,
            ValorMensal = 29.90m
        };
        _repositorioMock.Setup(x => x.ObterPorEmailAsync(assinante.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Assinante { Id = Guid.NewGuid() });

        await Assert.ThrowsAsync<InvalidOperationException>(() => _servico.CriarAsync(assinante));
    }

    [Fact]
    public async Task CriarAsync_EmailInvalido_LancaArgumentException()
    {
        var assinante = new Assinante
        {
            NomeCompleto = "João Silva",
            Email = "email-invalido",
            DataInicioAssinatura = DateTime.UtcNow.AddMonths(-1),
            Plano = PlanoAssinatura.Basico,
            ValorMensal = 29.90m
        };
        _repositorioMock.Setup(x => x.ObterPorEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Assinante?)null);

        await Assert.ThrowsAsync<ArgumentException>(() => _servico.CriarAsync(assinante));
    }

    [Fact]
    public async Task CriarAsync_DataInicioFutura_LancaArgumentException()
    {
        var assinante = new Assinante
        {
            NomeCompleto = "João Silva",
            Email = "joao@teste.com",
            DataInicioAssinatura = DateTime.UtcNow.AddDays(1),
            Plano = PlanoAssinatura.Basico,
            ValorMensal = 29.90m
        };
        _repositorioMock.Setup(x => x.ObterPorEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Assinante?)null);

        await Assert.ThrowsAsync<ArgumentException>(() => _servico.CriarAsync(assinante));
    }

    [Fact]
    public async Task CriarAsync_ValorMensalZero_LancaArgumentException()
    {
        var assinante = new Assinante
        {
            NomeCompleto = "João Silva",
            Email = "joao@teste.com",
            DataInicioAssinatura = DateTime.UtcNow.AddMonths(-1),
            Plano = PlanoAssinatura.Basico,
            ValorMensal = 0
        };
        _repositorioMock.Setup(x => x.ObterPorEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Assinante?)null);

        await Assert.ThrowsAsync<ArgumentException>(() => _servico.CriarAsync(assinante));
    }

    [Fact]
    public async Task CriarAsync_PlanoInvalido_LancaArgumentException()
    {
        var assinante = new Assinante
        {
            NomeCompleto = "João Silva",
            Email = "joao@teste.com",
            DataInicioAssinatura = DateTime.UtcNow.AddMonths(-1),
            Plano = (PlanoAssinatura)99,
            ValorMensal = 29.90m
        };
        _repositorioMock.Setup(x => x.ObterPorEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Assinante?)null);

        await Assert.ThrowsAsync<ArgumentException>(() => _servico.CriarAsync(assinante));
    }

    [Fact]
    public async Task CriarAsync_DadosValidos_InsereAssinante()
    {
        var assinante = new Assinante
        {
            NomeCompleto = "João Silva",
            Email = "joao@teste.com",
            DataInicioAssinatura = DateTime.UtcNow.AddMonths(-1),
            Plano = PlanoAssinatura.Basico,
            ValorMensal = 29.90m
        };
        _repositorioMock.Setup(x => x.ObterPorEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Assinante?)null);
        _repositorioMock.Setup(x => x.InserirAsync(It.IsAny<Assinante>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Assinante a, CancellationToken _) => a);

        var resultado = await _servico.CriarAsync(assinante);

        Assert.Equal(StatusAssinatura.Ativo, resultado.Status);
        Assert.NotEqual(Guid.Empty, resultado.Id);
        _repositorioMock.Verify(x => x.InserirAsync(It.IsAny<Assinante>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DesativarAsync_AssinanteNaoEncontrado_LancaInvalidOperationException()
    {
        var id = Guid.NewGuid();
        _repositorioMock.Setup(x => x.ObterPorIdAtivoAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Assinante?)null);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _servico.DesativarAsync(id));
    }

    [Fact]
    public async Task ExcluirAsync_AssinanteNaoEncontrado_LancaInvalidOperationException()
    {
        var id = Guid.NewGuid();
        _repositorioMock.Setup(x => x.ObterPorIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Assinante?)null);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _servico.ExcluirAsync(id));
    }

    [Fact]
    public async Task ListarAtivosAsync_RetornaListaDoRepositorio()
    {
        var assinantes = new List<Assinante>
        {
            new() { Id = Guid.NewGuid(), NomeCompleto = "João", Email = "joao@teste.com", Status = StatusAssinatura.Ativo }
        };
        _repositorioMock.Setup(x => x.ListarAtivosAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(assinantes);

        var resultado = await _servico.ListarAtivosAsync();

        Assert.Single(resultado);
        Assert.Equal("João", resultado.First().NomeCompleto);
    }

    [Fact]
    public async Task ObterPorIdAsync_AssinanteNaoEncontrado_RetornaNull()
    {
        var id = Guid.NewGuid();
        _repositorioMock.Setup(x => x.ObterPorIdAtivoAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Assinante?)null);

        var resultado = await _servico.ObterPorIdAsync(id);

        Assert.Null(resultado);
    }

    [Fact]
    public async Task ObterPorIdAsync_AssinanteEncontrado_RetornaAssinante()
    {
        var id = Guid.NewGuid();
        var assinante = new Assinante { Id = id, NomeCompleto = "Maria", Email = "maria@teste.com", Status = StatusAssinatura.Ativo };
        _repositorioMock.Setup(x => x.ObterPorIdAtivoAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(assinante);

        var resultado = await _servico.ObterPorIdAsync(id);

        Assert.NotNull(resultado);
        Assert.Equal("Maria", resultado.NomeCompleto);
    }

    [Fact]
    public async Task EditarAsync_AssinanteNaoEncontrado_RetornaNull()
    {
        var id = Guid.NewGuid();
        var assinante = new Assinante
        {
            NomeCompleto = "João Silva",
            Email = "joao@teste.com",
            DataInicioAssinatura = DateTime.UtcNow.AddMonths(-1),
            Plano = PlanoAssinatura.Basico,
            ValorMensal = 29.90m
        };
        _repositorioMock.Setup(x => x.ObterPorIdAtivoAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Assinante?)null);

        var resultado = await _servico.EditarAsync(id, assinante);

        Assert.Null(resultado);
        _repositorioMock.Verify(x => x.AtualizarAsync(It.IsAny<Assinante>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task EditarAsync_EmailDuplicadoDeOutroAssinante_LancaInvalidOperationException()
    {
        var id = Guid.NewGuid();
        var existente = new Assinante { Id = id, NomeCompleto = "João", Email = "joao@teste.com", Status = StatusAssinatura.Ativo };
        var assinante = new Assinante
        {
            NomeCompleto = "João Silva",
            Email = "outro@teste.com",
            DataInicioAssinatura = DateTime.UtcNow.AddMonths(-1),
            Plano = PlanoAssinatura.Basico,
            ValorMensal = 29.90m
        };
        var outroAssinante = new Assinante { Id = Guid.NewGuid(), Email = "outro@teste.com" };
        _repositorioMock.Setup(x => x.ObterPorIdAtivoAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existente);
        _repositorioMock.Setup(x => x.ObterPorEmailAsync("outro@teste.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(outroAssinante);

        await Assert.ThrowsAsync<InvalidOperationException>(() => _servico.EditarAsync(id, assinante));
    }

    [Fact]
    public async Task EditarAsync_DadosValidos_AtualizaAssinante()
    {
        var id = Guid.NewGuid();
        var existente = new Assinante
        {
            Id = id,
            NomeCompleto = "João",
            Email = "joao@teste.com",
            DataInicioAssinatura = DateTime.UtcNow.AddMonths(-2),
            Plano = PlanoAssinatura.Basico,
            ValorMensal = 29.90m,
            Status = StatusAssinatura.Ativo
        };
        var assinante = new Assinante
        {
            NomeCompleto = "João Silva Atualizado",
            Email = "joao@teste.com",
            DataInicioAssinatura = DateTime.UtcNow.AddMonths(-2),
            Plano = PlanoAssinatura.Premium,
            ValorMensal = 99.90m
        };
        _repositorioMock.Setup(x => x.ObterPorIdAtivoAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existente);
        _repositorioMock.Setup(x => x.ObterPorEmailAsync("joao@teste.com", It.IsAny<CancellationToken>()))
            .ReturnsAsync(existente);
        _repositorioMock.Setup(x => x.AtualizarAsync(It.IsAny<Assinante>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var resultado = await _servico.EditarAsync(id, assinante);

        Assert.NotNull(resultado);
        Assert.Equal("João Silva Atualizado", resultado.NomeCompleto);
        Assert.Equal(PlanoAssinatura.Premium, resultado.Plano);
        Assert.Equal(99.90m, resultado.ValorMensal);
        _repositorioMock.Verify(x => x.AtualizarAsync(existente, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public void CalcularTempoAssinaturaMeses_DataHoje_RetornaUm()
    {
        var dataInicio = DateTime.UtcNow.Date;
        var resultado = _servico.CalcularTempoAssinaturaMeses(dataInicio);
        Assert.Equal(1, resultado);
    }

    [Fact]
    public void CalcularTempoAssinaturaMeses_DataFutura_RetornaZero()
    {
        var dataInicio = DateTime.UtcNow.AddDays(1);
        var resultado = _servico.CalcularTempoAssinaturaMeses(dataInicio);
        Assert.Equal(0, resultado);
    }
}
