using Aplicação_SOLID.Models;
using Aplicação_SOLID.Services;

namespace Aplicação_SOLID.Interfaces;

public interface IDepartamentoComandoService
{
    Task<Resultado<Departamento>> CriarAsync(
        Departamento departamento,
        CancellationToken cancellationToken = default);

    Task<Resultado<Departamento>> AtualizarAsync(
        Departamento departamento,
        CancellationToken cancellationToken = default);

    Task<Resultado<bool>> ExcluirAsync(
        long id,
        CancellationToken cancellationToken = default);
}