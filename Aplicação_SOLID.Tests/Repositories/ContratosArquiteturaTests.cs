using Aplicação_SOLID.Interfaces;
using Aplicação_SOLID.Models;
using Aplicação_SOLID.Repositories;

namespace Aplicação_SOLID.Tests.Repositories;

public sealed class ContratosArquiteturaTests
{
    [Fact]
    [Trait("Id", "T-L2")]
    public void RepositorioSomenteLeitura_NaoImplementaEscrita()
    {
        RepositorioSomenteLeitura<Instituicao> repositorio = new();

        Assert.IsAssignableFrom<ILeituraRepository<Instituicao>>(
            repositorio);
        Assert.False(repositorio is IEscritaRepository<Instituicao>);
    }

    [Fact]
    [Trait("Id", "T-L3")]
    public async Task RepositorioIncorreto_OperacaoDeEscritaLancaExcecao()
    {
        RepositorioSomenteLeituraIncorreto<Instituicao> repositorio =
            new();

        await Assert.ThrowsAsync<NotSupportedException>(
            () => repositorio.AdicionarAsync(new Instituicao()));
    }

    [Fact]
    [Trait("Id", "T-I3")]
    public void Repositorios_NaoPrecisamImplementarExportadorJson()
    {
        RepositorioSomenteLeitura<Instituicao> leitura = new();
        RepositorioEmMemoria<Instituicao> memoria =
            new(instituicao => instituicao.InstituicaoID);

        Assert.False(leitura is IExportadorJson<Instituicao>);
        Assert.False(memoria is IExportadorJson<Instituicao>);
    }
}