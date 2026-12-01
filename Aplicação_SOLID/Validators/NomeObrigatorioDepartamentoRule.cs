using Aplicação_SOLID.Interfaces;
using Aplicação_SOLID.Models;

namespace Aplicação_SOLID.Validators;

public sealed class NomeObrigatorioDepartamentoRule
    : IRegraValidacaoAsync<Departamento>
{
    public Task<IReadOnlyCollection<string>> ValidarAsync(
        Departamento entidade,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyCollection<string> erros =
            string.IsNullOrWhiteSpace(entidade.Nome)
                ? new[] { "Nome é obrigatório." }
                : Array.Empty<string>();

        return Task.FromResult(erros);
    }
}