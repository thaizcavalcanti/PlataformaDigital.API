using Microsoft.EntityFrameworkCore;
using PlataformaDigital.Domain.Entities;
using PlataformaDigital.Domain.Enum;
using PlataformaDigital.Domain.Interfaces.Repositories;
using PlataformaDigital.Infra.Data.Contexts;

namespace PlataformaDigital.Infra.Data.Repositories;

public class RepositorioAssinante : IRepositorioAssinante
{
    private readonly PlataformaDigitalContext _context;

    public RepositorioAssinante(PlataformaDigitalContext context)
    {
        _context = context;
    }

    public async Task<Assinante?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Assinantes.FindAsync([id], cancellationToken);
    }

    public async Task<Assinante?> ObterPorIdAtivoAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Assinantes
            .FirstOrDefaultAsync(x => x.Id == id && x.Status == StatusAssinatura.Ativo, cancellationToken);
    }

    public async Task<Assinante?> ObterPorEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await _context.Assinantes
            .FirstOrDefaultAsync(x => x.Email == email, cancellationToken);
    }

    public async Task<IEnumerable<Assinante>> ListarAtivosAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Assinantes
            .Where(x => x.Status == StatusAssinatura.Ativo)
            .ToListAsync(cancellationToken);
    }

    public async Task<Assinante> InserirAsync(Assinante assinante, CancellationToken cancellationToken = default)
    {
        _context.Assinantes.Add(assinante);
        await _context.SaveChangesAsync(cancellationToken);
        return assinante;
    }

    public async Task AtualizarAsync(Assinante assinante, CancellationToken cancellationToken = default)
    {
        _context.Assinantes.Update(assinante);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task ExcluirAsync(Assinante assinante, CancellationToken cancellationToken = default)
    {
        _context.Assinantes.Remove(assinante);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
