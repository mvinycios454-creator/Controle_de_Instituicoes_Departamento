using Aplicação_SOLID.Interfaces;
using Aplicação_SOLID.Models;

namespace Aplicação_SOLID.Services;

public sealed class InstituicaoConsultaService
    : IInstituicaoConsultaService
{
    private readonly ILeituraRepository<Instituicao> _repository;

    public InstituicaoConsultaService(
        ILeituraRepository<Instituicao> repository)
    {
        _repository = repository;
    }

    public Task<IReadOnlyList<Instituicao>> ListarAsync(
        CancellationToken cancellationToken = default) =>
        _repository.ListarAsync(cancellationToken);

    public Task<Instituicao?> ObterPorIdAsync(
        long id,
        CancellationToken cancellationToken = default) =>
        _repository.ObterPorIdAsync(id, cancellationToken);
}