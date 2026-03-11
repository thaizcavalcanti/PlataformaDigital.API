using PlataformaDigital.Domain.Entities;

namespace PlataformaDigital.Application.Interfaces;

public interface IServicoAssinante
{
    Task<Assinante> CriarAsync(Assinante assinante, CancellationToken cancellationToken = default);
    Task<IEnumerable<Assinante>> ListarAtivosAsync(CancellationToken cancellationToken = default);
    Task<Assinante?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Assinante?> EditarAsync(Guid id, Assinante assinante, CancellationToken cancellationToken = default);
    Task DesativarAsync(Guid id, CancellationToken cancellationToken = default);
    Task ExcluirAsync(Guid id, CancellationToken cancellationToken = default);
    int CalcularTempoAssinaturaMeses(DateTime dataInicio);
}
