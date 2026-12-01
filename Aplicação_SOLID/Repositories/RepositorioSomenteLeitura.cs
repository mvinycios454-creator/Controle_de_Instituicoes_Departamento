using Aplicação_SOLID.Interfaces;

namespace Aplicação_SOLID.Repositories;

public sealed class RepositorioSomenteLeitura<T>
    : ILeituraRepository<T>
{
    public Task<IReadOnlyList<T>> ListarAsync(
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        return Task.FromResult<IReadOnlyList<T>>(
            Array.Empty<T>());
    }

    public Task<T?> ObterPorIdAsync(
        long id,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        return Task.FromResult<T?>(default);
    }
}