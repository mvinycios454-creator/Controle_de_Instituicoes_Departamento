using Aplicação_SOLID.Interfaces;
using Aplicação_SOLID.Models;

namespace Aplicação_SOLID.Services;

public sealed class InstituicaoComandoService
    : IInstituicaoComandoService
{
    private readonly IRepositorio<Instituicao> _repository;
    private readonly IValidadorAsync<Instituicao> _validador;
    private readonly IGeradorDeId<Instituicao> _geradorDeId;

    public InstituicaoComandoService(
        IRepositorio<Instituicao> repository,
        IValidadorAsync<Instituicao> validador,
        IGeradorDeId<Instituicao> geradorDeId)
    {
        _repository = repository;
        _validador = validador;
        _geradorDeId = geradorDeId;
    }

    public async Task<Resultado<Instituicao>> CriarAsync(
        Instituicao instituicao,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyCollection<string> erros =
            await _validador.ValidarAsync(instituicao, cancellationToken);

        if (erros.Count > 0)
        {
            return Resultado<Instituicao>.Falha(erros);
        }

        IReadOnlyList<Instituicao> itens =
            await _repository.ListarAsync(cancellationToken);

        instituicao.InstituicaoID = _geradorDeId.ProximoId(itens);

        await _repository.AdicionarAsync(instituicao, cancellationToken);

        return Resultado<Instituicao>.Ok(instituicao);
    }

    public async Task<Resultado<Instituicao>> AtualizarAsync(
        Instituicao instituicao,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyCollection<string> erros =
            await _validador.ValidarAsync(instituicao, cancellationToken);

        if (erros.Count > 0)
        {
            return Resultado<Instituicao>.Falha(erros);
        }

        bool atualizado = await _repository.AtualizarAsync(
            instituicao,
            cancellationToken);

        if (!atualizado)
        {
            return Resultado<Instituicao>.Falha(
                new[] { "Instituição não encontrada." });
        }

        return Resultado<Instituicao>.Ok(instituicao);
    }

    public async Task<Resultado<bool>> ExcluirAsync(
        long id,
        CancellationToken cancellationToken = default)
    {
        bool excluido = await _repository.ExcluirAsync(
            id,
            cancellationToken);

        if (!excluido)
        {
            return Resultado<bool>.Falha(
                new[] { "Instituição não encontrada." });
        }

        return Resultado<bool>.Ok(true);
    }
}