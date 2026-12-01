namespace Aplicação_SOLID.Interfaces;

public interface ILeituraRepository<T>
{
    Task<IReadOnlyList<T>> ListarAsync(
        CancellationToken cancellationToken = default);

    Task<T?> ObterPorIdAsync(
        long id,
        CancellationToken cancellationToken = default);
}