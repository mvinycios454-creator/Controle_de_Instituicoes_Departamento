using Aplicação_SOLID.Interfaces;
using Aplicação_SOLID.Models;

namespace Aplicação_SOLID.Validators;

public sealed class EnderecoObrigatorioRule
    : IRegraValidacaoAsync<Instituicao>
{
    public Task<IReadOnlyCollection<string>> ValidarAsync(
        Instituicao entidade,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyCollection<string> erros =
            string.IsNullOrWhiteSpace(entidade.Endereco)
                ? new[] { "Endereço é obrigatório." }
                : Array.Empty<string>();

        return Task.FromResult(erros);
    }
}