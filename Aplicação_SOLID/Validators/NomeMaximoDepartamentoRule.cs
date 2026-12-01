using Aplicação_SOLID.Interfaces;
using Aplicação_SOLID.Models;

namespace Aplicação_SOLID.Validators;

public sealed class NomeMaximoDepartamentoRule
    : IRegraValidacaoAsync<Departamento>
{
    public Task<IReadOnlyCollection<string>> ValidarAsync(
        Departamento entidade,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyCollection<string> erros =
            entidade.Nome.Length > 100
                ? new[] { "O nome pode ter no máximo 100 caracteres." }
                : Array.Empty<string>();

        return Task.FromResult(erros);
    }
}