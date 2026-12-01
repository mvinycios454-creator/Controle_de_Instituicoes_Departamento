using Aplicação_SOLID.Models;

namespace Aplicação_SOLID.Interfaces;

public interface IDepartamentoConsultaService
{
    Task<IReadOnlyList<Departamento>> ListarAsync(
        CancellationToken cancellationToken = default);

    Task<Departamento?> ObterPorIdAsync(
        long id,
        CancellationToken cancellationToken = default);
}