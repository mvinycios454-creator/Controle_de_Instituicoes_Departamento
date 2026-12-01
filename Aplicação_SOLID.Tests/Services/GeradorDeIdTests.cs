using Aplicação_SOLID.Models;
using Aplicação_SOLID.Services;

namespace Aplicação_SOLID.Tests.Services;

public sealed class GeradorDeIdTests
{
    [Fact]
    [Trait("Id", "T-S1")]
    public void ProximoId_QuandoListaVazia_RetornaUm()
    {
        GeradorDeId<Instituicao> gerador =
            new(instituicao => instituicao.InstituicaoID);

        long resultado = gerador.ProximoId(
            Array.Empty<Instituicao>());

        Assert.Equal(1, resultado);
    }

    [Fact]
    [Trait("Id", "T-S2")]
    public void ProximoId_ComIdsSequenciais_RetornaProximoId()
    {
        GeradorDeId<Instituicao> gerador =
            new(instituicao => instituicao.InstituicaoID);

        Instituicao[] instituicoes =
        {
            new() { InstituicaoID = 1 },
            new() { InstituicaoID = 2 },
            new() { InstituicaoID = 3 }
        };

        long resultado = gerador.ProximoId(instituicoes);

        Assert.Equal(4, resultado);
    }

    [Fact]
    [Trait("Id", "T-S3")]
    public void ProximoId_ComIdsNaoSequenciais_RetornaMaiorMaisUm()
    {
        GeradorDeId<Departamento> gerador =
            new(departamento => departamento.DepartamentoID);

        Departamento[] departamentos =
        {
            new() { DepartamentoID = 1 },
            new() { DepartamentoID = 5 }
        };

        long resultado = gerador.ProximoId(departamentos);

        Assert.Equal(6, resultado);
    }

    [Fact]
    [Trait("Id", "T-S4")]
    public void ProximoId_IgnoraIdsNulosDeInstituicao()
    {
        GeradorDeId<Instituicao> gerador =
            new(instituicao => instituicao.InstituicaoID);

        Instituicao[] instituicoes =
        {
            new() { InstituicaoID = null },
            new() { InstituicaoID = 5 },
            new() { InstituicaoID = null }
        };

        long resultado = gerador.ProximoId(instituicoes);

        Assert.Equal(6, resultado);
    }
}