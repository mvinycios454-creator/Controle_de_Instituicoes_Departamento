using Aplicação_SOLID.Interfaces;
using Aplicação_SOLID.Models;

namespace academicoAula.Validators;

public sealed class NomeObrigatorioInstituicaoRule
    : IRegraValidacaoAsync<Instituicao>
{
    public Task<IReadOnlyCollection<string>> ValidarAsync(
        Instituicao entidade,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyCollection<string> erros =
            string.IsNullOrWhiteSpace(entidade.Nome)
                ? new[] { "Nome é obrigatório." }
                : Array.Empty<string>();

        return Task.FromResult(erros);
    }
}