using Aplicação_SOLID.Interfaces;
using Aplicação_SOLID.Models;
using Aplicação_SOLID.Repositories;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;

namespace Aplicação_SOLID.Tests.Repositories;

public sealed class RepositorioJsonTests
{
    [Fact]
    [Trait("Id", "T-S9")]
    public async Task Listar_ArquivoInexistente_RetornaListaVazia()
    {
        using RepositorioJsonContexto<Instituicao> contexto =
            CriarInstituicaoContexto();

        IReadOnlyList<Instituicao> itens =
            await contexto.Repositorio.ListarAsync();

        Assert.Empty(itens);
    }

    [Fact]
    [Trait("Id", "T-S10")]
    public async Task RepositorioJson_GravaELêEntidade()
    {
        using RepositorioJsonContexto<Instituicao> contexto =
            CriarInstituicaoContexto();

        Instituicao original = new()
        {
            InstituicaoID = 1,
            Nome = "Instituto A",
            Endereco = "Rua A"
        };

        await contexto.Repositorio.AdicionarAsync(original);

        Instituicao? lida =
            await contexto.Repositorio.ObterPorIdAsync(1);

        Assert.Equal("Instituto A", lida?.Nome);
    }

    [Fact]
    [Trait("Id", "T-S11")]
    public async Task Listar_JsonCorrompido_RegistraErroEInformaFalha()
    {
        using RepositorioJsonContexto<Instituicao> contexto =
            CriarInstituicaoContexto();

        Directory.CreateDirectory(contexto.DiretorioDados);
        await File.WriteAllTextAsync(
            contexto.CaminhoArquivo,
            "{ json inválido");

        await Assert.ThrowsAsync<InvalidDataException>(
            () => contexto.Repositorio.ListarAsync());

        Assert.Contains(LogLevel.Error, contexto.NiveisRegistrados);
    }

    [Fact]
    [Trait("Id", "T-S12")]
    public async Task Listar_ComTokenCancelado_LancaCancelamento()
    {
        using RepositorioJsonContexto<Instituicao> contexto =
            CriarInstituicaoContexto();

        using CancellationTokenSource cancelamento = new();
        cancelamento.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => contexto.Repositorio.ListarAsync(
                cancelamento.Token));
    }

    [Fact]
    [Trait("Id", "T-S13")]
    public async Task AdicionarEmParalelo_NaoPerdeRegistros()
    {
        using RepositorioJsonContexto<Instituicao> contexto =
            CriarInstituicaoContexto();

        Task[] tarefas = Enumerable.Range(1, 20)
            .Select(id => contexto.Repositorio.AdicionarAsync(
                new Instituicao
                {
                    InstituicaoID = id,
                    Nome = $"Instituto {id}",
                    Endereco = "Rua A"
                }))
            .ToArray();

        await Task.WhenAll(tarefas);

        IReadOnlyList<Instituicao> itens =
            await contexto.Repositorio.ListarAsync();

        Assert.Equal(20, itens.Count);
    }

    private static RepositorioJsonContexto<Instituicao>
        CriarInstituicaoContexto()
    {
        string raizTemporaria = Path.Combine(
            Path.GetTempPath(),
            $"AplicacaoSolidTests-{Guid.NewGuid():N}");

        Directory.CreateDirectory(raizTemporaria);

        Mock<IHostEnvironment> ambiente = new();
        ambiente.SetupGet(item => item.ContentRootPath)
            .Returns(raizTemporaria);

        TestLogger<RepositorioJson<Instituicao>> logger = new();

        RepositorioJson<Instituicao> repositorio =
            new(
                Options.Create(new ArmazenamentoJsonOptions
                {
                    Diretorio = "dados"
                }),
                ambiente.Object,
                logger,
                "instituicoes.json",
                instituicao => instituicao.InstituicaoID);

        return new RepositorioJsonContexto<Instituicao>(
            repositorio,
            raizTemporaria,
            Path.Combine(
                raizTemporaria,
                "dados",
                "instituicoes.json"),
            logger);
    }
}

public sealed class RepositorioJsonContexto<T> : IDisposable
{
    private readonly string _raizTemporaria;

    public RepositorioJsonContexto(
        IRepositorio<T> repositorio,
        string raizTemporaria,
        string caminhoArquivo,
        TestLogger<RepositorioJson<T>> logger)
    {
        Repositorio = repositorio;
        _raizTemporaria = raizTemporaria;
        CaminhoArquivo = caminhoArquivo;
        Logger = logger;
    }

    public IRepositorio<T> Repositorio { get; }

    public string CaminhoArquivo { get; }

    public string DiretorioDados =>
        Path.GetDirectoryName(CaminhoArquivo)!;

    public TestLogger<RepositorioJson<T>> Logger { get; }

    public IReadOnlyCollection<LogLevel> NiveisRegistrados =>
        Logger.NiveisRegistrados;

    public void Dispose()
    {
        if (Directory.Exists(_raizTemporaria))
        {
            Directory.Delete(_raizTemporaria, recursive: true);
        }
    }
}

public sealed class TestLogger<T> : ILogger<T>
{
    private readonly List<LogLevel> _niveisRegistrados = new();

    public IReadOnlyCollection<LogLevel> NiveisRegistrados =>
        _niveisRegistrados;

    public IDisposable? BeginScope<TState>(TState state)
        where TState : notnull =>
        NullScope.Instancia;

    public bool IsEnabled(LogLevel logLevel) => true;

    public void Log<TState>(
        LogLevel logLevel,
        EventId eventId,
        TState state,
        Exception? exception,
        Func<TState, Exception?, string> formatter)
    {
        _niveisRegistrados.Add(logLevel);
    }

    private sealed class NullScope : IDisposable
    {
        public static NullScope Instancia { get; } = new();

        public void Dispose()
        {
        }
    }
}