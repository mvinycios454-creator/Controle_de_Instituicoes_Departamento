using System.Text.Json;
using Aplicação_SOLID.Interfaces;
using Microsoft.Extensions.Options;

namespace Aplicação_SOLID.Repositories;

public sealed class RepositorioJson<T> : IRepositorio<T>
{
    private static readonly JsonSerializerOptions OpcoesJson = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true
    };

    private readonly string _caminhoArquivo;
    private readonly Func<T, long?> _obterId;
    private readonly ILogger<RepositorioJson<T>> _logger;
    private readonly SemaphoreSlim _semaforo = new(1, 1);

    public RepositorioJson(
        IOptions<ArmazenamentoJsonOptions> options,
        IHostEnvironment ambiente,
        ILogger<RepositorioJson<T>> logger,
        string nomeArquivo,
        Func<T, long?> obterId)
    {
        string diretorio = options.Value.Diretorio;

        _caminhoArquivo = Path.Combine(
            Path.GetFullPath(
                Path.Combine(ambiente.ContentRootPath, diretorio)),
            nomeArquivo);

        _obterId = obterId;
        _logger = logger;
    }

    public async Task<IReadOnlyList<T>> ListarAsync(
        CancellationToken cancellationToken = default)
    {
        await _semaforo.WaitAsync(cancellationToken);

        try
        {
            List<T> itens = await LerTodosAsync(cancellationToken);
            return itens.ToArray();
        }
        finally
        {
            _semaforo.Release();
        }
    }

    public async Task<T?> ObterPorIdAsync(
        long id,
        CancellationToken cancellationToken = default)
    {
        await _semaforo.WaitAsync(cancellationToken);

        try
        {
            List<T> itens = await LerTodosAsync(cancellationToken);

            return itens.FirstOrDefault(
                item => _obterId(item) == id);
        }
        finally
        {
            _semaforo.Release();
        }
    }

    public async Task AdicionarAsync(
        T entidade,
        CancellationToken cancellationToken = default)
    {
        await _semaforo.WaitAsync(cancellationToken);

        try
        {
            List<T> itens = await LerTodosAsync(cancellationToken);
            itens.Add(entidade);

            await GravarTodosAsync(itens, cancellationToken);
        }
        finally
        {
            _semaforo.Release();
        }
    }

    public async Task<bool> AtualizarAsync(
        T entidade,
        CancellationToken cancellationToken = default)
    {
        await _semaforo.WaitAsync(cancellationToken);

        try
        {
            List<T> itens = await LerTodosAsync(cancellationToken);
            long? id = _obterId(entidade);

            int indice = itens.FindIndex(
                item => _obterId(item) == id);

            if (indice < 0)
            {
                return false;
            }

            itens[indice] = entidade;
            await GravarTodosAsync(itens, cancellationToken);
            return true;
        }
        finally
        {
            _semaforo.Release();
        }
    }

    public async Task<bool> ExcluirAsync(
        long id,
        CancellationToken cancellationToken = default)
    {
        await _semaforo.WaitAsync(cancellationToken);

        try
        {
            List<T> itens = await LerTodosAsync(cancellationToken);

            int indice = itens.FindIndex(
                item => _obterId(item) == id);

            if (indice < 0)
            {
                return false;
            }

            itens.RemoveAt(indice);
            await GravarTodosAsync(itens, cancellationToken);
            return true;
        }
        finally
        {
            _semaforo.Release();
        }
    }

    private async Task<List<T>> LerTodosAsync(
        CancellationToken cancellationToken)
    {
        if (!File.Exists(_caminhoArquivo))
        {
            return new List<T>();
        }

        string json = await File.ReadAllTextAsync(
            _caminhoArquivo,
            cancellationToken);

        try
        {
            return JsonSerializer.Deserialize<List<T>>(
                json,
                OpcoesJson) ?? new List<T>();
        }
        catch (JsonException ex)
        {
            _logger.LogError(
                ex,
                "O arquivo JSON {Arquivo} está corrompido.",
                _caminhoArquivo);

            throw new InvalidDataException(
                $"O arquivo JSON '{_caminhoArquivo}' está corrompido.",
                ex);
        }
    }

    private async Task GravarTodosAsync(
        IReadOnlyCollection<T> itens,
        CancellationToken cancellationToken)
    {
        string? diretorio = Path.GetDirectoryName(_caminhoArquivo);

        if (diretorio is not null)
        {
            Directory.CreateDirectory(diretorio);
        }

        string json = JsonSerializer.Serialize(itens, OpcoesJson);

        await File.WriteAllTextAsync(
            _caminhoArquivo,
            json,
            cancellationToken);
    }
}