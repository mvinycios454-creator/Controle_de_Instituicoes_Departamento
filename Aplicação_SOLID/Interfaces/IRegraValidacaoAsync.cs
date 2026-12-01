namespace Aplicação_SOLID.Interfaces;

public interface IRegraValidacaoAsync<T>
{
    Task<IReadOnlyCollection<string>> ValidarAsync(
        T entidade,
        CancellationToken cancellationToken = default);
}