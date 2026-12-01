using Aplicação_SOLID.Interfaces;

namespace Aplicação_SOLID.Validators;

public sealed class ValidadorAsync<T> : IValidadorAsync<T>
{
    private readonly IReadOnlyCollection<IRegraValidacaoAsync<T>> _regras;

    public ValidadorAsync(IEnumerable<IRegraValidacaoAsync<T>> regras)
    {
        _regras = regras.ToArray();
    }

    public async Task<IReadOnlyCollection<string>> ValidarAsync(
        T entidade,
        CancellationToken cancellationToken = default)
    {
        List<string> erros = new();

        foreach (IRegraValidacaoAsync<T> regra in _regras)
        {
            IReadOnlyCollection<string> errosDaRegra =
                await regra.ValidarAsync(entidade, cancellationToken);

            erros.AddRange(errosDaRegra);
        }

        return erros;
    }
}