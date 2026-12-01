using Aplicação_SOLID.Services;

namespace Aplicação_SOLID.Tests.Results;

public sealed class ResultadoTests
{
    [Fact]
    [Trait("Id", "T-R1")]
    public void Ok_ExpõeValorESucesso()
    {
        Resultado<string> resultado = Resultado<string>.Ok("Pronto");

        Assert.True(resultado.Sucesso);
        Assert.Equal("Pronto", resultado.Valor);
    }

    [Fact]
    [Trait("Id", "T-R2")]
    public void Falha_ExpõeErrosESucessoFalso()
    {
        Resultado<string> resultado = Resultado<string>.Falha(
            new[] { "Nome obrigatório." });

        Assert.False(resultado.Sucesso);
        Assert.Contains("Nome obrigatório.", resultado.Erros);
    }

    [Fact]
    [Trait("Id", "T-R3")]
    public void Valor_QuandoResultadoFalha_LancaExcecaoDefinida()
    {
        Resultado<string> resultado = Resultado<string>.Falha(
            new[] { "Operação inválida." });

        InvalidOperationException excecao =
            Assert.Throws<InvalidOperationException>(
                () => _ = resultado.Valor);

        Assert.Equal(
            "Um resultado com falha não possui valor.",
            excecao.Message);
    }
}