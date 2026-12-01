using Aplicação_SOLID.Models;
using Aplicação_SOLID.Services;

namespace Aplicação_SOLID.Interfaces;

public interface IInstituicaoComandoService
{
    Task<Resultado<Instituicao>> CriarAsync(
        Instituicao instituicao,
        CancellationToken cancellationToken = default);

    Task<Resultado<Instituicao>> AtualizarAsync(
        Instituicao instituicao,
        CancellationToken cancellationToken = default);

    Task<Resultado<bool>> ExcluirAsync(
        long id,
        CancellationToken cancellationToken = default);
}