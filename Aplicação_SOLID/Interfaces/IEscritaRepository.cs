namespace Aplicação_SOLID.Interfaces;

public interface IEscritaRepository<T>
{
    Task AdicionarAsync(
        T entidade,
        CancellationToken cancellationToken = default);

    Task<bool> AtualizarAsync(
        T entidade,
        CancellationToken cancellationToken = default);

    Task<bool> ExcluirAsync(
        long id,
        CancellationToken cancellationToken = default);
}