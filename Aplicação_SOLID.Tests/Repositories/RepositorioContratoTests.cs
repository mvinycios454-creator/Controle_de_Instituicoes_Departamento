using Aplicação_SOLID.Interfaces;
using Aplicação_SOLID.Models;
using Aplicação_SOLID.Repositories;
using Xunit;

namespace Aplicação_SOLID.Tests.Repositories;

public abstract class RepositorioContratoTests<T>
    where T : class
{
    protected abstract ContextoRepositorio<T> CriarContexto();

    protected abstract T CriarEntidade(long id, string nome);

    protected abstract long? ObterId(T entidade);

    protected abstract string ObterNome(T entidade);

    [Fact]
    [Trait("Id", "T-L1")]
    public async Task Listar_QuandoRepositorioVazio_RetornaListaVazia()
    {
        using ContextoRepositorio<T> contexto = CriarContexto();

        IReadOnlyList<T> itens =
            await contexto.Repositorio.ListarAsync();

        Assert.Empty(itens);
    }

    [Fact]
    [Trait("Id", "T-L1")]
    public async Task AdicionarEObter_EncontraEntidadePeloId()
    {
        using ContextoRepositorio<T> contexto = CriarContexto();
        T entidade = CriarEntidade(1, "Registro A");

        await contexto.Repositorio.AdicionarAsync(entidade);

        T? encontrada =
            await contexto.Repositorio.ObterPorIdAsync(1);

        Assert.NotNull(encontrada);
        Assert.Equal(1, ObterId(encontrada));
    }

    [Fact]
    [Trait("Id", "T-L1")]
    public async Task ObterPorId_QuandoNaoExiste_RetornaNulo()
    {
        using ContextoRepositorio<T> contexto = CriarContexto();

        T? encontrada =
            await contexto.Repositorio.ObterPorIdAsync(999);

        Assert.Null(encontrada);
    }

    [Fact]
    [Trait("Id", "T-L1")]
    public async Task Atualizar_AlteraEntidadeSemMudarSuaPosicao()
    {
        using ContextoRepositorio<T> contexto = CriarContexto();

        await contexto.Repositorio.AdicionarAsync(
            CriarEntidade(1, "Primeira"));

        await contexto.Repositorio.AdicionarAsync(
            CriarEntidade(2, "Segunda"));

        bool atualizada =
            await contexto.Repositorio.AtualizarAsync(
                CriarEntidade(1, "Primeira atualizada"));

        IReadOnlyList<T> itens =
            await contexto.Repositorio.ListarAsync();

        Assert.True(atualizada);
        Assert.Equal(new long?[] { 1, 2 }, itens.Select(ObterId));
        Assert.Equal("Primeira atualizada", ObterNome(itens[0]));
    }

    [Fact]
    [Trait("Id", "T-L1")]
    public async Task Atualizar_QuandoIdNaoExiste_RetornaFalso()
    {
        using ContextoRepositorio<T> contexto = CriarContexto();

        bool atualizada =
            await contexto.Repositorio.AtualizarAsync(
                CriarEntidade(999, "Não existe"));

        Assert.False(atualizada);
    }

    [Fact]
    [Trait("Id", "T-L1")]
    public async Task Excluir_RemoveEntidadeExistente()
    {
        using ContextoRepositorio<T> contexto = CriarContexto();

        await contexto.Repositorio.AdicionarAsync(
            CriarEntidade(1, "Registro A"));

        bool excluida =
            await contexto.Repositorio.ExcluirAsync(1);

        IReadOnlyList<T> itens =
            await contexto.Repositorio.ListarAsync();

        Assert.True(excluida);
        Assert.Empty(itens);
    }

    [Fact]
    [Trait("Id", "T-L1")]
    public async Task Excluir_QuandoIdNaoExiste_RetornaFalso()
    {
        using ContextoRepositorio<T> contexto = CriarContexto();

        bool excluida =
            await contexto.Repositorio.ExcluirAsync(999);

        Assert.False(excluida);
    }
}

public sealed class ContextoRepositorio<T> : IDisposable
    where T : class
{
    private readonly Action _limpar;

    public ContextoRepositorio(
        IRepositorio<T> repositorio,
        Action? limpar = null)
    {
        Repositorio = repositorio;
        _limpar = limpar ?? (() => { });
    }

    public IRepositorio<T> Repositorio { get; }

    public void Dispose()
    {
        _limpar();
    }
}

public sealed class InstituicaoEmMemoriaContratoTests
    : RepositorioContratoTests<Instituicao>
{
    protected override ContextoRepositorio<Instituicao> CriarContexto() =>
        new(new RepositorioEmMemoria<Instituicao>(
            entidade => entidade.InstituicaoID));

    protected override Instituicao CriarEntidade(long id, string nome) =>
        new()
        {
            InstituicaoID = id,
            Nome = nome,
            Endereco = "Rua A"
        };

    protected override long? ObterId(Instituicao entidade) =>
        entidade.InstituicaoID;

    protected override string ObterNome(Instituicao entidade) =>
        entidade.Nome;
}

public sealed class DepartamentoEmMemoriaContratoTests
    : RepositorioContratoTests<Departamento>
{
    protected override ContextoRepositorio<Departamento> CriarContexto() =>
        new(new RepositorioEmMemoria<Departamento>(
            entidade => entidade.DepartamentoID));

    protected override Departamento CriarEntidade(long id, string nome) =>
        new()
        {
            DepartamentoID = id,
            Nome = nome
        };

    protected override long? ObterId(Departamento entidade) =>
        entidade.DepartamentoID;

    protected override string ObterNome(Departamento entidade) =>
        entidade.Nome;
}