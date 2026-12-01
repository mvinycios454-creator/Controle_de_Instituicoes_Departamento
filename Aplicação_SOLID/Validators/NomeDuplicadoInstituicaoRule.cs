using Aplicação_SOLID.Interfaces;
using Aplicação_SOLID.Models;

namespace Aplicação_SOLID.Validators;

public sealed class NomeDuplicadoInstituicaoRule
    : IRegraValidacaoAsync<Instituicao>
{
    private readonly ILeituraRepository<Instituicao> _repository;

    public NomeDuplicadoInstituicaoRule(
        ILeituraRepository<Instituicao> repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyCollection<string>> ValidarAsync(
        Instituicao entidade,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Instituicao> existentes =
            await _repository.ListarAsync(cancellationToken);

        bool duplicado = existentes.Any(item =>
            item.InstituicaoID != entidade.InstituicaoID &&
            string.Equals(
                item.Nome,
                entidade.Nome,
                StringComparison.OrdinalIgnoreCase));

        return duplicado
            ? new[] { "Já existe uma instituição com esse nome." }
            : Array.Empty<string>();
    }
}