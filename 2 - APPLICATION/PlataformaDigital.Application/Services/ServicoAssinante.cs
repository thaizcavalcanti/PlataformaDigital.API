using PlataformaDigital.Domain.Entities;
using PlataformaDigital.Domain.Enum;
using PlataformaDigital.Domain.Interfaces.Repositories;
using PlataformaDigital.Application.Interfaces;

namespace PlataformaDigital.Application.Services;

public class ServicoAssinante : IServicoAssinante
{
    private readonly IRepositorioAssinante _repositorio;

    public ServicoAssinante(IRepositorioAssinante repositorio)
    {
        _repositorio = repositorio;
    }

    public int CalcularTempoAssinaturaMeses(DateTime dataInicio)
    {
        var hoje = DateTime.UtcNow.Date;
        var inicio = dataInicio.Date;
        if (inicio > hoje) return 0;
        var meses = ((hoje.Year - inicio.Year) * 12) + (hoje.Month - inicio.Month);
        return Math.Max(1, meses);
    }

    public async Task<Assinante> CriarAsync(Assinante assinante, CancellationToken cancellationToken = default)
    {
        ValidarRegrasCriacao(assinante);
        var existente = await _repositorio.ObterPorEmailAsync(assinante.Email, cancellationToken);
        if (existente != null)
            throw new InvalidOperationException("E-mail já cadastrado no sistema.");
        assinante.Id = Guid.NewGuid();
        assinante.Status = StatusAssinatura.Ativo;
        return await _repositorio.InserirAsync(assinante, cancellationToken);
    }

    public async Task<IEnumerable<Assinante>> ListarAtivosAsync(CancellationToken cancellationToken = default)
    {
        return await _repositorio.ListarAtivosAsync(cancellationToken);
    }

    public async Task<Assinante?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _repositorio.ObterPorIdAtivoAsync(id, cancellationToken);
    }

    public async Task<Assinante?> EditarAsync(Guid id, Assinante assinante, CancellationToken cancellationToken = default)
    {
        var existente = await _repositorio.ObterPorIdAtivoAsync(id, cancellationToken);
        if (existente == null) return null;
        ValidarRegrasEdicao(assinante);
        var emailExistente = await _repositorio.ObterPorEmailAsync(assinante.Email, cancellationToken);
        if (emailExistente != null && emailExistente.Id != id)
            throw new InvalidOperationException("E-mail já cadastrado no sistema.");
        existente.NomeCompleto = assinante.NomeCompleto;
        existente.Email = assinante.Email;
        existente.DataInicioAssinatura = assinante.DataInicioAssinatura;
        existente.Plano = assinante.Plano;
        existente.ValorMensal = assinante.ValorMensal;
        await _repositorio.AtualizarAsync(existente, cancellationToken);
        return existente;
    }

    public async Task DesativarAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var existente = await _repositorio.ObterPorIdAtivoAsync(id, cancellationToken);
        if (existente == null)
            throw new InvalidOperationException("Assinante não encontrado ou já inativo.");
        existente.Status = StatusAssinatura.Inativo;
        await _repositorio.AtualizarAsync(existente, cancellationToken);
    }

    public async Task ExcluirAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var existente = await _repositorio.ObterPorIdAsync(id, cancellationToken);
        if (existente == null)
            throw new InvalidOperationException("Assinante não encontrado.");
        await _repositorio.ExcluirAsync(existente, cancellationToken);
    }

    private static void ValidarRegrasCriacao(Assinante assinante)
    {
        ValidarEmail(assinante.Email);
        ValidarDataInicio(assinante.DataInicioAssinatura);
        ValidarValorMensal(assinante.ValorMensal);
        ValidarPlano(assinante.Plano);
    }

    private static void ValidarRegrasEdicao(Assinante assinante)
    {
        ValidarEmail(assinante.Email);
        ValidarDataInicio(assinante.DataInicioAssinatura);
        ValidarValorMensal(assinante.ValorMensal);
        ValidarPlano(assinante.Plano);
    }

    private static void ValidarPlano(PlanoAssinatura plano)
    {
        if (!System.Enum.IsDefined(typeof(PlanoAssinatura), plano))
            throw new ArgumentException("Plano inválido. Use 1 (Básico), 2 (Padrão) ou 3 (Premium).");
    }

    private static void ValidarEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("E-mail é obrigatório.");
        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            if (addr.Address != email)
                throw new ArgumentException("E-mail inválido.");
        }
        catch
        {
            throw new ArgumentException("E-mail inválido.");
        }
    }

    private static void ValidarDataInicio(DateTime dataInicio)
    {
        if (dataInicio.Date > DateTime.UtcNow.Date)
            throw new ArgumentException("Data de início da assinatura não pode ser maior que a data atual.");
    }

    private static void ValidarValorMensal(decimal valor)
    {
        if (valor <= 0)
            throw new ArgumentException("Valor mensal da assinatura deve ser maior que zero.");
    }
}
