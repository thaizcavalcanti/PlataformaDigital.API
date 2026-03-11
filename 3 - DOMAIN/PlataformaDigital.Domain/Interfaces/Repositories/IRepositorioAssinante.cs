using PlataformaDigital.Domain.Entities;

namespace PlataformaDigital.Domain.Interfaces.Repositories;

public interface IRepositorioAssinante
{
    Task<Assinante?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Assinante?> ObterPorIdAtivoAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Assinante?> ObterPorEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<IEnumerable<Assinante>> ListarAtivosAsync(CancellationToken cancellationToken = default);
    Task<Assinante> InserirAsync(Assinante assinante, CancellationToken cancellationToken = default);
    Task AtualizarAsync(Assinante assinante, CancellationToken cancellationToken = default);
    Task ExcluirAsync(Assinante assinante, CancellationToken cancellationToken = default);
}
