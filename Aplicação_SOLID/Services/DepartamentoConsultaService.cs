using Aplicação_SOLID.Interfaces;
using Aplicação_SOLID.Models;

namespace Aplicação_SOLID.Services;

public sealed class DepartamentoConsultaService
    : IDepartamentoConsultaService
{
    private readonly ILeituraRepository<Departamento> _repository;

    public DepartamentoConsultaService(
        ILeituraRepository<Departamento> repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<Departamento>> ListarAsync(
        CancellationToken cancellationToken = default) =>
        _repository.ListarAsync(cancellationToken);

    public Task<Departamento?> ObterPorIdAsync(
        long id,
        CancellationToken cancellationToken = default) =>
        _repository.ObterPorIdAsync(id, cancellationToken);
}