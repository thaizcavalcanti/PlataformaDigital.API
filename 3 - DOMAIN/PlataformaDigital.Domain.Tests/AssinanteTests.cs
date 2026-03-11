using PlataformaDigital.Domain.Entities;
using PlataformaDigital.Domain.Enum;
using Xunit;

namespace PlataformaDigital.Domain.Tests;

public class AssinanteTests
{
    [Fact]
    public void Assinante_DeveTerPropriedadesCorretas()
    {
        var id = Guid.NewGuid();
        var assinante = new Assinante
        {
            Id = id,
            NomeCompleto = "João Silva",
            Email = "joao@teste.com",
            DataInicioAssinatura = DateTime.UtcNow.AddMonths(-1),
            Plano = PlanoAssinatura.Basico,
            ValorMensal = 29.90m,
            Status = StatusAssinatura.Ativo
        };

        Assert.Equal(id, assinante.Id);
        Assert.Equal("João Silva", assinante.NomeCompleto);
        Assert.Equal("joao@teste.com", assinante.Email);
        Assert.Equal(PlanoAssinatura.Basico, assinante.Plano);
        Assert.Equal(29.90m, assinante.ValorMensal);
        Assert.Equal(StatusAssinatura.Ativo, assinante.Status);
    }

    /// <summary>
    /// Testa os valores definidos para o enum PlanoAssinatura, verificando se os valores são corretos 
    /// e não estão vazios ou foram alterados.
    /// </summary>
    [Fact]
    public void PlanoAssinatura_ValoresDefinidos()
    {
        Assert.Equal(1, (int)PlanoAssinatura.Basico);
        Assert.Equal(2, (int)PlanoAssinatura.Padrao);
        Assert.Equal(3, (int)PlanoAssinatura.Premium);
    }

    /// <summary>
    /// Testa os valores definidos para o enum StatusAssinatura, verificando se os valores são corretos 
    /// e não estão vazios ou foram alterados.
    /// </summary>
    [Fact]
    public void StatusAssinatura_ValoresDefinidos()
    {
        Assert.Equal(0, (int)StatusAssinatura.Inativo);
        Assert.Equal(1, (int)StatusAssinatura.Ativo);
    }
}
