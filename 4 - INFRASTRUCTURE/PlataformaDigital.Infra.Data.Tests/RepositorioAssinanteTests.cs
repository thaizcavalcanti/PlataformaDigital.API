using Microsoft.EntityFrameworkCore;
using PlataformaDigital.Domain.Entities;
using PlataformaDigital.Domain.Enum;
using PlataformaDigital.Infra.Data.Contexts;
using PlataformaDigital.Infra.Data.Repositories;
using Xunit;

namespace PlataformaDigital.Infra.Data.Tests;

public class RepositorioAssinanteTests : IDisposable
{
    private readonly PlataformaDigitalContext _context;
    private readonly RepositorioAssinante _repositorio;

    public RepositorioAssinanteTests()
    {
        var options = new DbContextOptionsBuilder<PlataformaDigitalContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        _context = new PlataformaDigitalContext(options);
        _repositorio = new RepositorioAssinante(_context);
    }

    public void Dispose() => _context.Dispose();

    [Fact]
    public async Task InserirAsync_AssinanteValido_PersisteNoContexto()
    {
        var assinante = new Assinante
        {
            Id = Guid.NewGuid(),
            NomeCompleto = "João Silva",
            Email = "joao@teste.com",
            DataInicioAssinatura = DateTime.UtcNow.AddMonths(-1),
            Plano = PlanoAssinatura.Basico,
            ValorMensal = 29.90m,
            Status = StatusAssinatura.Ativo
        };

        var resultado = await _repositorio.InserirAsync(assinante);

        Assert.Equal(assinante.Id, resultado.Id);
        var noBanco = await _context.Assinantes.FindAsync(assinante.Id);
        Assert.NotNull(noBanco);
        Assert.Equal("João Silva", noBanco.NomeCompleto);
    }

    [Fact]
    public async Task ObterPorIdAsync_AssinanteExistente_RetornaAssinante()
    {
        var id = Guid.NewGuid();
        var assinante = new Assinante
        {
            Id = id,
            NomeCompleto = "Maria",
            Email = "maria@teste.com",
            DataInicioAssinatura = DateTime.UtcNow.AddMonths(-1),
            Plano = PlanoAssinatura.Premium,
            ValorMensal = 99.90m,
            Status = StatusAssinatura.Ativo
        };
        _context.Assinantes.Add(assinante);
        await _context.SaveChangesAsync();

        var resultado = await _repositorio.ObterPorIdAsync(id);

        Assert.NotNull(resultado);
        Assert.Equal("Maria", resultado.NomeCompleto);
    }

    [Fact]
    public async Task ObterPorIdAsync_AssinanteInexistente_RetornaNull()
    {
        var resultado = await _repositorio.ObterPorIdAsync(Guid.NewGuid());
        Assert.Null(resultado);
    }

    [Fact]
    public async Task ObterPorIdAtivoAsync_AssinanteAtivo_RetornaAssinante()
    {
        var id = Guid.NewGuid();
        var assinante = new Assinante
        {
            Id = id,
            NomeCompleto = "Pedro",
            Email = "pedro@teste.com",
            DataInicioAssinatura = DateTime.UtcNow.AddMonths(-1),
            Plano = PlanoAssinatura.Padrao,
            ValorMensal = 49.90m,
            Status = StatusAssinatura.Ativo
        };
        _context.Assinantes.Add(assinante);
        await _context.SaveChangesAsync();

        var resultado = await _repositorio.ObterPorIdAtivoAsync(id);

        Assert.NotNull(resultado);
        Assert.Equal(StatusAssinatura.Ativo, resultado.Status);
    }

    [Fact]
    public async Task ObterPorIdAtivoAsync_AssinanteInativo_RetornaNull()
    {
        var id = Guid.NewGuid();
        var assinante = new Assinante
        {
            Id = id,
            NomeCompleto = "Inativo",
            Email = "inativo@teste.com",
            DataInicioAssinatura = DateTime.UtcNow.AddMonths(-1),
            Plano = PlanoAssinatura.Basico,
            ValorMensal = 29.90m,
            Status = StatusAssinatura.Inativo
        };
        _context.Assinantes.Add(assinante);
        await _context.SaveChangesAsync();

        var resultado = await _repositorio.ObterPorIdAtivoAsync(id);

        Assert.Null(resultado);
    }

    [Fact]
    public async Task ObterPorEmailAsync_EmailExistente_RetornaAssinante()
    {
        var assinante = new Assinante
        {
            Id = Guid.NewGuid(),
            NomeCompleto = "Email Test",
            Email = "unico@teste.com",
            DataInicioAssinatura = DateTime.UtcNow.AddMonths(-1),
            Plano = PlanoAssinatura.Basico,
            ValorMensal = 29.90m,
            Status = StatusAssinatura.Ativo
        };
        _context.Assinantes.Add(assinante);
        await _context.SaveChangesAsync();

        var resultado = await _repositorio.ObterPorEmailAsync("unico@teste.com");

        Assert.NotNull(resultado);
        Assert.Equal("unico@teste.com", resultado.Email);
    }

    [Fact]
    public async Task ObterPorEmailAsync_EmailInexistente_RetornaNull()
    {
        var resultado = await _repositorio.ObterPorEmailAsync("naoexiste@teste.com");
        Assert.Null(resultado);
    }

    [Fact]
    public async Task ListarAtivosAsync_RetornaApenasAtivos()
    {
        _context.Assinantes.AddRange(
            new Assinante
            {
                Id = Guid.NewGuid(),
                NomeCompleto = "Ativo 1",
                Email = "ativo1@teste.com",
                DataInicioAssinatura = DateTime.UtcNow.AddMonths(-1),
                Plano = PlanoAssinatura.Basico,
                ValorMensal = 29.90m,
                Status = StatusAssinatura.Ativo
            },
            new Assinante
            {
                Id = Guid.NewGuid(),
                NomeCompleto = "Inativo",
                Email = "inativo@teste.com",
                DataInicioAssinatura = DateTime.UtcNow.AddMonths(-1),
                Plano = PlanoAssinatura.Basico,
                ValorMensal = 29.90m,
                Status = StatusAssinatura.Inativo
            },
            new Assinante
            {
                Id = Guid.NewGuid(),
                NomeCompleto = "Ativo 2",
                Email = "ativo2@teste.com",
                DataInicioAssinatura = DateTime.UtcNow.AddMonths(-1),
                Plano = PlanoAssinatura.Premium,
                ValorMensal = 99.90m,
                Status = StatusAssinatura.Ativo
            });
        await _context.SaveChangesAsync();

        var resultado = await _repositorio.ListarAtivosAsync();

        Assert.Equal(2, resultado.Count());
        Assert.All(resultado, a => Assert.Equal(StatusAssinatura.Ativo, a.Status));
    }

    [Fact]
    public async Task AtualizarAsync_AlteraDadosNoBanco()
    {
        var assinante = new Assinante
        {
            Id = Guid.NewGuid(),
            NomeCompleto = "Original",
            Email = "original@teste.com",
            DataInicioAssinatura = DateTime.UtcNow.AddMonths(-1),
            Plano = PlanoAssinatura.Basico,
            ValorMensal = 29.90m,
            Status = StatusAssinatura.Ativo
        };
        _context.Assinantes.Add(assinante);
        await _context.SaveChangesAsync();

        assinante.NomeCompleto = "Atualizado";
        assinante.ValorMensal = 59.90m;
        await _repositorio.AtualizarAsync(assinante);

        var noBanco = await _context.Assinantes.FindAsync(assinante.Id);
        Assert.NotNull(noBanco);
        Assert.Equal("Atualizado", noBanco.NomeCompleto);
        Assert.Equal(59.90m, noBanco.ValorMensal);
    }

    [Fact]
    public async Task ExcluirAsync_RemoveDoBanco()
    {
        var assinante = new Assinante
        {
            Id = Guid.NewGuid(),
            NomeCompleto = "Para Excluir",
            Email = "excluir@teste.com",
            DataInicioAssinatura = DateTime.UtcNow.AddMonths(-1),
            Plano = PlanoAssinatura.Basico,
            ValorMensal = 29.90m,
            Status = StatusAssinatura.Ativo
        };
        _context.Assinantes.Add(assinante);
        await _context.SaveChangesAsync();

        await _repositorio.ExcluirAsync(assinante);

        var noBanco = await _context.Assinantes.FindAsync(assinante.Id);
        Assert.Null(noBanco);
    }
}
