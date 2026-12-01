using Aplicação_SOLID.Interfaces;
using Aplicação_SOLID.Models;

namespace Aplicação_SOLID.Validators;

public sealed class NomeDuplicadoDepartamentoRule
    : IRegraValidacaoAsync<Departamento>
{
    private readonly ILeituraRepository<Departamento> _repository;

    public NomeDuplicadoDepartamentoRule(
        ILeituraRepository<Departamento> repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyCollection<string>> ValidarAsync(
        Departamento entidade,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Departamento> existentes =
            await _repository.ListarAsync(cancellationToken);

        bool duplicado = existentes.Any(item =>
            item.DepartamentoID != entidade.DepartamentoID &&
            string.Equals(
                item.Nome,
                entidade.Nome,
                StringComparison.OrdinalIgnoreCase));

        return duplicado
            ? new[] { "Já existe um departamento com esse nome." }
            : Array.Empty<string>();
    }
}