using Aplicação_SOLID.Models;

namespace Aplicação_SOLID.Interfaces;

public interface IInstituicaoConsultaService
{
    Task<IReadOnlyList<Instituicao>> ListarAsync(
        CancellationToken cancellationToken = default);

    Task<Instituicao?> ObterPorIdAsync(
        long id,
        CancellationToken cancellationToken = default);
}