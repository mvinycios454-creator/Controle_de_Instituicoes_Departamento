using Aplicação_SOLID.Interfaces;

namespace Aplicação_SOLID.Repositories;

public sealed class RepositorioEmMemoria<T> : IRepositorio<T>
{
    private readonly List<T> _itens = new();
    private readonly Func<T, long?> _obterId;
    private readonly object _trava = new();

    public RepositorioEmMemoria(Func<T, long?> obterId)
    {
        _obterId = obterId;
    }

    public Task<IReadOnlyList<T>> ListarAsync(
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (_trava)
        {
            return Task.FromResult<IReadOnlyList<T>>(
                _itens.ToArray());
        }
    }

    public Task<T?> ObterPorIdAsync(
        long id,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (_trava)
        {
            T? item = _itens.FirstOrDefault(
                entidade => _obterId(entidade) == id);

            return Task.FromResult(item);
        }
    }

    public Task AdicionarAsync(
        T entidade,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (_trava)
        {
            _itens.Add(entidade);
        }

        return Task.CompletedTask;
    }

    public Task<bool> AtualizarAsync(
        T entidade,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (_trava)
        {
            long? id = _obterId(entidade);

            int indice = _itens.FindIndex(
                item => _obterId(item) == id);

            if (indice < 0)
            {
                return Task.FromResult(false);
            }

            _itens[indice] = entidade;
            return Task.FromResult(true);
        }
    }

    public Task<bool> ExcluirAsync(
        long id,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (_trava)
        {
            int indice = _itens.FindIndex(
                item => _obterId(item) == id);

            if (indice < 0)
            {
                return Task.FromResult(false);
            }

            _itens.RemoveAt(indice);
            return Task.FromResult(true);
        }
    }
}