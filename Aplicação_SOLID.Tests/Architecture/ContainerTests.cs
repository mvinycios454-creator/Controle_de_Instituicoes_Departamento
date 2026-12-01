using Aplicação_SOLID.Interfaces;
using Aplicação_SOLID.Models;
using Aplicação_SOLID.Repositories;
using Aplicação_SOLID.Services;
using Aplicação_SOLID.Validators;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Aplicação_SOLID.Tests.Architecture;

public sealed class ContainerTests
{
    [Fact]
    [Trait("Id", "T-O7")]
    public async Task TodasAsRegrasDaAplicacao_EstaoRegistradasNoContainer()
    {
        await using WebApplicationFactory<Program> fabrica = new();
        IServiceProvider servicos = fabrica.Services;

        Type[] regrasDaAplicacao = typeof(ValidadorAsync<>)
            .Assembly
            .GetTypes()
            .Where(tipo => tipo is { IsClass: true, IsAbstract: false })
            .Where(ImplementaRegraDeValidacao)
            .ToArray();

        foreach (Type regra in regrasDaAplicacao)
        {
            Type contrato = regra.GetInterfaces()
                .Single(tipo =>
                    tipo.IsGenericType &&
                    tipo.GetGenericTypeDefinition() ==
                    typeof(IRegraValidacaoAsync<>));

            IEnumerable<object?> regrasRegistradas =
                (IEnumerable<object?>)servicos.GetRequiredService(
                    typeof(IEnumerable<>).MakeGenericType(
                        contrato.GetGenericArguments()[0]));

            Assert.Contains(
                regrasRegistradas,
                instancia => instancia?.GetType() == regra);
        }
    }

    [Fact]
    [Trait("Id", "T-D4")]
    public async Task ContainerComValidacaoDeEscopos_ResolveServicos()
    {
        await using WebApplicationFactory<Program> fabrica = new();
        using IServiceScope escopo =
            fabrica.Services.CreateScope();

        Assert.NotNull(escopo.ServiceProvider
            .GetRequiredService<IInstituicaoConsultaService>());

        Assert.NotNull(escopo.ServiceProvider
            .GetRequiredService<IDepartamentoConsultaService>());

        Assert.NotNull(escopo.ServiceProvider
            .GetRequiredService<IInstituicaoComandoService>());

        Assert.NotNull(escopo.ServiceProvider
            .GetRequiredService<IDepartamentoComandoService>());

        Assert.NotNull(escopo.ServiceProvider
            .GetRequiredService<IValidadorAsync<Instituicao>>());

        Assert.NotNull(escopo.ServiceProvider
            .GetRequiredService<IValidadorAsync<Departamento>>());
    }

    [Fact]
    [Trait("Id", "T-D6")]
    public async Task ConfiguracaoJsonVazia_FalhaComMensagemClara()
    {
        ArmazenamentoJsonOptionsValidator validador = new();

        ValidateOptionsResult resultado = validador.Validate(
            Options.DefaultName,
            new ArmazenamentoJsonOptions { Diretorio = "" });

        Assert.False(resultado.Succeeded);
        Assert.Contains("não pode estar vazia", resultado.FailureMessage);
    }

    private static bool ImplementaRegraDeValidacao(Type tipo) =>
        tipo.GetInterfaces().Any(interfaceType =>
            interfaceType.IsGenericType &&
            interfaceType.GetGenericTypeDefinition() ==
            typeof(IRegraValidacaoAsync<>));
}