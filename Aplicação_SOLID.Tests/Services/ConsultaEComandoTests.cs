using Aplicação_SOLID.Interfaces;
using Aplicação_SOLID.Models;
using Aplicação_SOLID.Services;
using Moq;

namespace Aplicação_SOLID.Tests.Services;

public sealed class ConsultaEComandoTests
{
    [Fact]
    [Trait("Id", "T-I1")]
    public async Task ConsultaInstituicao_UsaSomenteRepositorioDeLeitura()
    {
        Mock<ILeituraRepository<Instituicao>> repositorio =
            new(MockBehavior.Strict);

        repositorio
            .Setup(item => item.ListarAsync(
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((IReadOnlyList<Instituicao>)
                Array.Empty<Instituicao>());

        InstituicaoConsultaService servico =
            new(repositorio.Object);

        IReadOnlyList<Instituicao> resultado =
            await servico.ListarAsync();

        Assert.Empty(resultado);
        repositorio.Verify(
            item => item.ListarAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    [Trait("Id", "T-I1")]
    public async Task ConsultaDepartamento_UsaSomenteRepositorioDeLeitura()
    {
        Mock<ILeituraRepository<Departamento>> repositorio =
            new(MockBehavior.Strict);

        repositorio
            .Setup(item => item.ListarAsync(
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((IReadOnlyList<Departamento>)
                Array.Empty<Departamento>());

        DepartamentoConsultaService servico =
            new(repositorio.Object);

        IReadOnlyList<Departamento> resultado =
            await servico.ListarAsync();

        Assert.Empty(resultado);
        repositorio.Verify(
            item => item.ListarAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    [Trait("Id", "T-I2")]
    public async Task ConsultaInstituicao_NaoExecutaOperacoesDeEscrita()
    {
        Mock<IRepositorio<Instituicao>> repositorio =
            new(MockBehavior.Strict);

        repositorio
            .Setup(item => item.ListarAsync(
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((IReadOnlyList<Instituicao>)
                Array.Empty<Instituicao>());

        ILeituraRepository<Instituicao> leitura =
            repositorio.As<ILeituraRepository<Instituicao>>().Object;

        InstituicaoConsultaService servico = new(leitura);

        await servico.ListarAsync();

        repositorio.Verify(
            item => item.AdicionarAsync(
                It.IsAny<Instituicao>(),
                It.IsAny<CancellationToken>()),
            Times.Never);

        repositorio.Verify(
            item => item.AtualizarAsync(
                It.IsAny<Instituicao>(),
                It.IsAny<CancellationToken>()),
            Times.Never);

        repositorio.Verify(
            item => item.ExcluirAsync(
                It.IsAny<long>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    [Trait("Id", "T-I2")]
    public async Task ConsultaDepartamento_NaoExecutaOperacoesDeEscrita()
    {
        Mock<IRepositorio<Departamento>> repositorio =
            new(MockBehavior.Strict);

        repositorio
            .Setup(item => item.ListarAsync(
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((IReadOnlyList<Departamento>)
                Array.Empty<Departamento>());

        ILeituraRepository<Departamento> leitura =
            repositorio.As<ILeituraRepository<Departamento>>().Object;

        DepartamentoConsultaService servico = new(leitura);

        await servico.ListarAsync();

        repositorio.Verify(
            item => item.AdicionarAsync(
                It.IsAny<Departamento>(),
                It.IsAny<CancellationToken>()),
            Times.Never);

        repositorio.Verify(
            item => item.AtualizarAsync(
                It.IsAny<Departamento>(),
                It.IsAny<CancellationToken>()),
            Times.Never);

        repositorio.Verify(
            item => item.ExcluirAsync(
                It.IsAny<long>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    [Trait("Id", "T-S16")]
    public async Task CriarInstituicao_ValidaGeraIdEPersisteNessaOrdem()
    {
        List<string> chamadas = new();

        Mock<IRepositorio<Instituicao>> repositorio =
            new(MockBehavior.Strict);

        Mock<IValidadorAsync<Instituicao>> validador =
            new(MockBehavior.Strict);

        Mock<IGeradorDeId<Instituicao>> gerador =
            new(MockBehavior.Strict);

        validador
            .Setup(item => item.ValidarAsync(
                It.IsAny<Instituicao>(),
                It.IsAny<CancellationToken>()))
            .Callback(() => chamadas.Add("validar"))
            .ReturnsAsync((IReadOnlyCollection<string>)
                Array.Empty<string>());

        repositorio
            .Setup(item => item.ListarAsync(
                It.IsAny<CancellationToken>()))
            .Callback(() => chamadas.Add("listar"))
            .ReturnsAsync((IReadOnlyList<Instituicao>)
                Array.Empty<Instituicao>());

        gerador
            .Setup(item => item.ProximoId(
                It.IsAny<IEnumerable<Instituicao>>()))
            .Callback(() => chamadas.Add("gerar-id"))
            .Returns(1);

        repositorio
            .Setup(item => item.AdicionarAsync(
                It.IsAny<Instituicao>(),
                It.IsAny<CancellationToken>()))
            .Callback(() => chamadas.Add("adicionar"))
            .Returns(Task.CompletedTask);

        InstituicaoComandoService servico =
            new(repositorio.Object, validador.Object, gerador.Object);

        Resultado<Instituicao> resultado = await servico.CriarAsync(
            new Instituicao
            {
                Nome = "Instituto A",
                Endereco = "Rua A"
            });

        Assert.True(resultado.Sucesso);
        Assert.Equal(
            new[] { "validar", "listar", "gerar-id", "adicionar" },
            chamadas);
    }

    [Fact]
    [Trait("Id", "T-S16")]
    public async Task CriarDepartamento_ValidaGeraIdEPersisteNessaOrdem()
    {
        List<string> chamadas = new();

        Mock<IRepositorio<Departamento>> repositorio =
            new(MockBehavior.Strict);

        Mock<IValidadorAsync<Departamento>> validador =
            new(MockBehavior.Strict);

        Mock<IGeradorDeId<Departamento>> gerador =
            new(MockBehavior.Strict);

        validador
            .Setup(item => item.ValidarAsync(
                It.IsAny<Departamento>(),
                It.IsAny<CancellationToken>()))
            .Callback(() => chamadas.Add("validar"))
            .ReturnsAsync((IReadOnlyCollection<string>)
                Array.Empty<string>());

        repositorio
            .Setup(item => item.ListarAsync(
                It.IsAny<CancellationToken>()))
            .Callback(() => chamadas.Add("listar"))
            .ReturnsAsync((IReadOnlyList<Departamento>)
                Array.Empty<Departamento>());

        gerador
            .Setup(item => item.ProximoId(
                It.IsAny<IEnumerable<Departamento>>()))
            .Callback(() => chamadas.Add("gerar-id"))
            .Returns(1);

        repositorio
            .Setup(item => item.AdicionarAsync(
                It.IsAny<Departamento>(),
                It.IsAny<CancellationToken>()))
            .Callback(() => chamadas.Add("adicionar"))
            .Returns(Task.CompletedTask);

        DepartamentoComandoService servico =
            new(repositorio.Object, validador.Object, gerador.Object);

        Resultado<Departamento> resultado =
            await servico.CriarAsync(
                new Departamento { Nome = "Engenharia" });

        Assert.True(resultado.Sucesso);
        Assert.Equal(
            new[] { "validar", "listar", "gerar-id", "adicionar" },
            chamadas);
    }

    [Fact]
    [Trait("Id", "T-D1")]
    [Trait("Id", "T-D3")]
    public async Task CriarInstituicaoValida_ChamaAdicaoUmaVez_SemAcessarArquivo()
    {
        Mock<IRepositorio<Instituicao>> repositorio =
            new(MockBehavior.Strict);

        repositorio
            .Setup(item => item.ListarAsync(
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((IReadOnlyList<Instituicao>)
                Array.Empty<Instituicao>());

        repositorio
            .Setup(item => item.AdicionarAsync(
                It.IsAny<Instituicao>(),
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        Mock<IValidadorAsync<Instituicao>> validador =
            new(MockBehavior.Strict);

        validador
            .Setup(item => item.ValidarAsync(
                It.IsAny<Instituicao>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((IReadOnlyCollection<string>)
                Array.Empty<string>());

        Mock<IGeradorDeId<Instituicao>> gerador =
            new(MockBehavior.Strict);

        gerador
            .Setup(item => item.ProximoId(
                It.IsAny<IEnumerable<Instituicao>>()))
            .Returns(1);

        InstituicaoComandoService servico =
            new(repositorio.Object, validador.Object, gerador.Object);

        await servico.CriarAsync(
            new Instituicao
            {
                Nome = "Instituto A",
                Endereco = "Rua A"
            });

        repositorio.Verify(
            item => item.AdicionarAsync(
                It.IsAny<Instituicao>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    [Trait("Id", "T-D1")]
    [Trait("Id", "T-D3")]
    public async Task CriarDepartamentoValido_ChamaAdicaoUmaVez_SemAcessarArquivo()
    {
        Mock<IRepositorio<Departamento>> repositorio =
            new(MockBehavior.Strict);

        repositorio
            .Setup(item => item.ListarAsync(
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((IReadOnlyList<Departamento>)
                Array.Empty<Departamento>());

        repositorio
            .Setup(item => item.AdicionarAsync(
                It.IsAny<Departamento>(),
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        Mock<IValidadorAsync<Departamento>> validador =
            new(MockBehavior.Strict);

        validador
            .Setup(item => item.ValidarAsync(
                It.IsAny<Departamento>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((IReadOnlyCollection<string>)
                Array.Empty<string>());

        Mock<IGeradorDeId<Departamento>> gerador =
            new(MockBehavior.Strict);

        gerador
            .Setup(item => item.ProximoId(
                It.IsAny<IEnumerable<Departamento>>()))
            .Returns(1);

        DepartamentoComandoService servico =
            new(repositorio.Object, validador.Object, gerador.Object);

        await servico.CriarAsync(
            new Departamento { Nome = "Engenharia" });

        repositorio.Verify(
            item => item.AdicionarAsync(
                It.IsAny<Departamento>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    [Trait("Id", "T-D2")]
    [Trait("Id", "T-D3")]
    public async Task CriarInstituicaoInvalida_NaoPersisteNemAcessaArquivo()
    {
        Mock<IRepositorio<Instituicao>> repositorio =
            new(MockBehavior.Strict);

        Mock<IValidadorAsync<Instituicao>> validador =
            new(MockBehavior.Strict);

        validador
            .Setup(item => item.ValidarAsync(
                It.IsAny<Instituicao>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((IReadOnlyCollection<string>)
                new[] { "Nome é obrigatório." });

        Mock<IGeradorDeId<Instituicao>> gerador =
            new(MockBehavior.Strict);

        InstituicaoComandoService servico =
            new(repositorio.Object, validador.Object, gerador.Object);

        Resultado<Instituicao> resultado = await servico.CriarAsync(
            new Instituicao { Nome = "", Endereco = "" });

        Assert.False(resultado.Sucesso);
        repositorio.Verify(
            item => item.AdicionarAsync(
                It.IsAny<Instituicao>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    [Trait("Id", "T-D2")]
    [Trait("Id", "T-D3")]
    public async Task CriarDepartamentoInvalido_NaoPersisteNemAcessaArquivo()
    {
        Mock<IRepositorio<Departamento>> repositorio =
            new(MockBehavior.Strict);

        Mock<IValidadorAsync<Departamento>> validador =
            new(MockBehavior.Strict);

        validador
            .Setup(item => item.ValidarAsync(
                It.IsAny<Departamento>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((IReadOnlyCollection<string>)
                new[] { "Nome é obrigatório." });

        Mock<IGeradorDeId<Departamento>> gerador =
            new(MockBehavior.Strict);

        DepartamentoComandoService servico =
            new(repositorio.Object, validador.Object, gerador.Object);

        Resultado<Departamento> resultado =
            await servico.CriarAsync(new Departamento { Nome = "" });

        Assert.False(resultado.Sucesso);
        repositorio.Verify(
            item => item.AdicionarAsync(
                It.IsAny<Departamento>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }
}