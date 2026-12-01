namespace Aplicação_SOLID.Services;
public sealed class Resultado<T>
{
    private readonly T? _valor;

    private Resultado(
        bool sucesso,
        T? valor,
        IReadOnlyList<string> erros)
    {
        Sucesso = sucesso;
        _valor = valor;
        Erros = erros;
    }

    public bool Sucesso { get; }

    public IReadOnlyList<string> Erros { get; }

    public T Valor => Sucesso
        ? _valor!
        : throw new InvalidOperationException(
            "Um resultado com falha não possui valor.");

    public static Resultado<T> Ok(T valor) =>
        new(true, valor, Array.Empty<string>());

    public static Resultado<T> Falha(IEnumerable<string> erros) =>
        new(false, default, erros.ToArray());
}