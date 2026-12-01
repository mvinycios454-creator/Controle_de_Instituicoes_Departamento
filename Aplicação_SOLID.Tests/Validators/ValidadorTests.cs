using academicoAula.Validators;
using Aplicação_SOLID.Interfaces;
using Aplicação_SOLID.Models;
using Aplicação_SOLID.Validators;
using Moq;

namespace Aplicação_SOLID.Tests.Validators;

public sealed class ValidadorTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [Trait("Id", "T-S5")]
    public async Task Instituicao_NomeVazio_RetornaErro(string? nome)
    {
        NomeObrigatorioInstituicaoRule regra = new();

        IReadOnlyCollection<string> erros = await regra.ValidarAsync(
            new Instituicao { Nome = nome!, Endereco = "Rua A" });

        Assert.Contains("Nome é obrigatório.", erros);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [Trait("Id", "T-S5")]
    public async Task Departamento_NomeVazio_RetornaErro(string? nome)
    {
        NomeObrigatorioDepartamentoRule regra = new();

        IReadOnlyCollection<string> erros = await regra.ValidarAsync(
            new Departamento { Nome = nome! });

        Assert.Contains("Nome é obrigatório.", erros);
    }

    [Fact]
    [Trait("Id", "T-S6")]
    public async Task Instituicao_NomeAcimaDoLimite_RetornaErro()
    {
        NomeMaximoInstituicaoRule regra = new();
        Instituicao instituicao = new()
        {
            Nome = new string('A', 101),
            Endereco = "Rua A"
        };

        IReadOnlyCollection<string> erros =
            await regra.ValidarAsync(instituicao);

        Assert.Contains(
            "O nome pode ter no máximo 100 caracteres.",
            erros);
    }

    [Fact]
    [Trait("Id", "T-S6")]
    public async Task Departamento_NomeAcimaDoLimite_RetornaErro()
    {
        NomeMaximoDepartamentoRule regra = new();
        Departamento departamento = new()
        {
            Nome = new string('A', 101)
        };

        IReadOnlyCollection<string> erros =
            await regra.ValidarAsync(departamento);

        Assert.Contains(
            "O nome pode ter no máximo 100 caracteres.",
            erros);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [Trait("Id", "T-S7")]
    public async Task Instituicao_EnderecoVazio_RetornaErro(string? endereco)
    {
        EnderecoObrigatorioRule regra = new();

        IReadOnlyCollection<string> erros = await regra.ValidarAsync(
            new Instituicao { Nome = "Instituto A", Endereco = endereco! });

        Assert.Contains("Endereço é obrigatório.", erros);
    }

    [Fact]
    [Trait("Id", "T-S8")]
    public async Task InstituicaoValida_ValidadorSemDuplicidades_RetornaSucesso()
    {
        Mock<ILeituraRepository<Instituicao>> repositorio = new();
        repositorio
            .Setup(item => item.ListarAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<Instituicao>());

        IRegraValidacaoAsync<Instituicao>[] regras =
        {
            new NomeObrigatorioInstituicaoRule(),
            new NomeMaximoInstituicaoRule(),
            new EnderecoObrigatorioRule(),
            new NomeDuplicadoInstituicaoRule(repositorio.Object)
        };

        ValidadorAsync<Instituicao> validador = new(regras);

        IReadOnlyCollection<string> erros =
            await validador.ValidarAsync(
                new Instituicao
                {
                    Nome = "Instituto A",
                    Endereco = "Rua A"
                });

        Assert.Empty(erros);
    }

    [Fact]
    [Trait("Id", "T-S8")]
    public async Task DepartamentoValido_ValidadorSemDuplicidades_RetornaSucesso()
    {
        Mock<ILeituraRepository<Departamento>> repositorio = new();
        repositorio
            .Setup(item => item.ListarAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<Departamento>());

        IRegraValidacaoAsync<Departamento>[] regras =
        {
            new NomeObrigatorioDepartamentoRule(),
            new NomeMaximoDepartamentoRule(),
            new NomeDuplicadoDepartamentoRule(repositorio.Object)
        };

        ValidadorAsync<Departamento> validador = new(regras);

        IReadOnlyCollection<string> erros =
            await validador.ValidarAsync(
                new Departamento { Nome = "Engenharia" });

        Assert.Empty(erros);
    }

    [Fact]
    [Trait("Id", "T-O1")]
    public async Task ValidadorSemRegras_RetornaSucesso()
    {
        ValidadorAsync<Departamento> validador =
            new(Array.Empty<IRegraValidacaoAsync<Departamento>>());

        IReadOnlyCollection<string> erros =
            await validador.ValidarAsync(
                new Departamento { Nome = "Engenharia" });

        Assert.Empty(erros);
    }

    [Fact]
    [Trait("Id", "T-O2")]
    public async Task ValidadorComVariosErros_AgregaTodos()
    {
        IRegraValidacaoAsync<Departamento>[] regras =
        {
            new RegraFalsa<Departamento>("Erro um."),
            new RegraFalsa<Departamento>("Erro dois.")
        };

        ValidadorAsync<Departamento> validador = new(regras);

        IReadOnlyCollection<string> erros =
            await validador.ValidarAsync(
                new Departamento { Nome = "Engenharia" });

        Assert.Equal(new[] { "Erro um.", "Erro dois." }, erros);
    }

    [Fact]
    [Trait("Id", "T-O3")]
    public async Task RegraNomeObrigatorioInstituicao_FalhaIsoladamente()
    {
        NomeObrigatorioInstituicaoRule regra = new();

        IReadOnlyCollection<string> erros = await regra.ValidarAsync(
            new Instituicao { Nome = "", Endereco = "Rua A" });

        Assert.Single(erros);
    }

    [Fact]
    [Trait("Id", "T-O3")]
    public async Task RegraEnderecoObrigatorio_FalhaIsoladamente()
    {
        EnderecoObrigatorioRule regra = new();

        IReadOnlyCollection<string> erros = await regra.ValidarAsync(
            new Instituicao { Nome = "Instituto A", Endereco = "" });

        Assert.Single(erros);
    }

    [Fact]
    [Trait("Id", "T-O3")]
    public async Task RegraNomeObrigatorioDepartamento_FalhaIsoladamente()
    {
        NomeObrigatorioDepartamentoRule regra = new();

        IReadOnlyCollection<string> erros =
            await regra.ValidarAsync(new Departamento { Nome = "" });

        Assert.Single(erros);
    }

    [Fact]
    [Trait("Id", "T-O3")]
    public async Task RegraNomeDuplicadoInstituicao_FalhaIsoladamente()
    {
        Mock<ILeituraRepository<Instituicao>> repositorio = new();
        repositorio
            .Setup(item => item.ListarAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[]
            {
                new Instituicao
                {
                    InstituicaoID = 1,
                    Nome = "Instituto A",
                    Endereco = "Rua A"
                }
            });

        NomeDuplicadoInstituicaoRule regra =
            new(repositorio.Object);

        IReadOnlyCollection<string> erros = await regra.ValidarAsync(
            new Instituicao
            {
                Nome = "Instituto A",
                Endereco = "Rua B"
            });

        Assert.Single(erros);
    }

    [Fact]
    [Trait("Id", "T-O3")]
    public async Task RegraNomeDuplicadoDepartamento_FalhaIsoladamente()
    {
        Mock<ILeituraRepository<Departamento>> repositorio = new();
        repositorio
            .Setup(item => item.ListarAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[]
            {
                new Departamento { DepartamentoID = 1, Nome = "Engenharia" }
            });

        NomeDuplicadoDepartamentoRule regra =
            new(repositorio.Object);

        IReadOnlyCollection<string> erros = await regra.ValidarAsync(
            new Departamento { Nome = "Engenharia" });

        Assert.Single(erros);
    }

    [Theory]
    [InlineData("Instituto A", "instituto a")]
    [InlineData("INSTITUTO A", "Instituto A")]
    [Trait("Id", "T-O4")]
    public async Task NomeDuplicadoInstituicao_IgnoraMaiusculas(
        string existente,
        string novo)
    {
        Mock<ILeituraRepository<Instituicao>> repositorio = new();
        repositorio
            .Setup(item => item.ListarAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[]
            {
                new Instituicao
                {
                    InstituicaoID = 1,
                    Nome = existente,
                    Endereco = "Rua A"
                }
            });

        NomeDuplicadoInstituicaoRule regra =
            new(repositorio.Object);

        IReadOnlyCollection<string> erros = await regra.ValidarAsync(
            new Instituicao { Nome = novo, Endereco = "Rua B" });

        Assert.NotEmpty(erros);
    }

    [Theory]
    [InlineData("Engenharia", "ENGENHARIA")]
    [Trait("Id", "T-O4")]
    public async Task NomeDuplicadoDepartamento_IgnoraMaiusculas(
        string existente,
        string novo)
    {
        Mock<ILeituraRepository<Departamento>> repositorio = new();
        repositorio
            .Setup(item => item.ListarAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[]
            {
                new Departamento { DepartamentoID = 1, Nome = existente }
            });

        NomeDuplicadoDepartamentoRule regra =
            new(repositorio.Object);

        IReadOnlyCollection<string> erros = await regra.ValidarAsync(
            new Departamento { Nome = novo });

        Assert.NotEmpty(erros);
    }

    [Fact]
    [Trait("Id", "T-O5")]
    public async Task NomeDuplicadoInstituicaoNaEdicao_IgnoraProprioRegistro()
    {
        Mock<ILeituraRepository<Instituicao>> repositorio = new();
        repositorio
            .Setup(item => item.ListarAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[]
            {
                new Instituicao
                {
                    InstituicaoID = 7,
                    Nome = "Instituto A",
                    Endereco = "Rua A"
                }
            });

        NomeDuplicadoInstituicaoRule regra =
            new(repositorio.Object);

        IReadOnlyCollection<string> erros = await regra.ValidarAsync(
            new Instituicao
            {
                InstituicaoID = 7,
                Nome = "Instituto A",
                Endereco = "Rua A"
            });

        Assert.Empty(erros);
    }

    [Fact]
    [Trait("Id", "T-O5")]
    public async Task NomeDuplicadoDepartamentoNaEdicao_IgnoraProprioRegistro()
    {
        Mock<ILeituraRepository<Departamento>> repositorio = new();
        repositorio
            .Setup(item => item.ListarAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new[]
            {
                new Departamento { DepartamentoID = 7, Nome = "Engenharia" }
            });

        NomeDuplicadoDepartamentoRule regra =
            new(repositorio.Object);

        IReadOnlyCollection<string> erros = await regra.ValidarAsync(
            new Departamento
            {
                DepartamentoID = 7,
                Nome = "Engenharia"
            });

        Assert.Empty(erros);
    }

    [Fact]
    [Trait("Id", "T-O6")]
    public async Task Validador_RegraNovaAdicionada_AgregaErroSemAlterarValidador()
    {
        IRegraValidacaoAsync<Departamento>[] regras =
        {
            new RegraFalsa<Departamento>("Regra nova.")
        };

        ValidadorAsync<Departamento> validador = new(regras);

        IReadOnlyCollection<string> erros =
            await validador.ValidarAsync(
                new Departamento { Nome = "Engenharia" });

        Assert.Contains("Regra nova.", erros);
    }

    private sealed class RegraFalsa<T> : IRegraValidacaoAsync<T>
    {
        private readonly string _erro;

        public RegraFalsa(string erro)
        {
            _erro = erro;
        }

        public Task<IReadOnlyCollection<string>> ValidarAsync(
            T entidade,
            CancellationToken cancellationToken = default)
        {
            IReadOnlyCollection<string> erros = new[] { _erro };
            return Task.FromResult(erros);
        }
    }
}