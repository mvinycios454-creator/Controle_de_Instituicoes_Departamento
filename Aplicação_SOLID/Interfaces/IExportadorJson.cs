namespace Aplicação_SOLID.Interfaces;

public interface IExportadorJson<T>
{
    Task<string> ExportarAsync(
        IReadOnlyCollection<T> entidades,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<T>> ImportarAsync(
        string json,
        CancellationToken cancellationToken = default);
}