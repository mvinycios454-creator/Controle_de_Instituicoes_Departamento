using Aplicação_SOLID.Interfaces;
using Aplicação_SOLID.Models;

namespace Aplicação_SOLID.Services;

public sealed class DepartamentoComandoService
    : IDepartamentoComandoService
{
    private readonly IRepositorio<Departamento> _repository;
    private readonly IValidadorAsync<Departamento> _validador;
    private readonly IGeradorDeId<Departamento> _geradorDeId;

    public DepartamentoComandoService(
        IRepositorio<Departamento> repository,
        IValidadorAsync<Departamento> validador,
        IGeradorDeId<Departamento> geradorDeId)
    {
        _repository = repository;
        _validador = validador;
        _geradorDeId = geradorDeId;
    }

    public async Task<Resultado<Departamento>> CriarAsync(
        Departamento departamento,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyCollection<string> erros =
            await _validador.ValidarAsync(departamento, cancellationToken);

        if (erros.Count > 0)
        {
            return Resultado<Departamento>.Falha(erros);
        }

        IReadOnlyList<Departamento> itens =
            await _repository.ListarAsync(cancellationToken);

        departamento.DepartamentoID = _geradorDeId.ProximoId(itens);

        await _repository.AdicionarAsync(departamento, cancellationToken);

        return Resultado<Departamento>.Ok(departamento);
    }

    public async Task<Resultado<Departamento>> AtualizarAsync(
        Departamento departamento,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyCollection<string> erros =
            await _validador.ValidarAsync(departamento, cancellationToken);

        if (erros.Count > 0)
        {
            return Resultado<Departamento>.Falha(erros);
        }

        bool atualizado = await _repository.AtualizarAsync(
            departamento,
            cancellationToken);

        if (!atualizado)
        {
            return Resultado<Departamento>.Falha(
                new[] { "Departamento não encontrado." });
        }

        return Resultado<Departamento>.Ok(departamento);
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
                new[] { "Departamento não encontrado." });
        }

        return Resultado<bool>.Ok(true);
    }
}