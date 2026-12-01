using Aplicação_SOLID.Controllers;
using Aplicação_SOLID.Interfaces;
using Aplicação_SOLID.Models;
using Aplicação_SOLID.Services;
using Aplicação_SOLID.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace Aplicação_SOLID.Tests.Controllers;

public sealed class InstituicaoControllerTests
{
    private readonly Mock<IInstituicaoConsultaService> _consulta = new();
    private readonly Mock<IInstituicaoComandoService> _comando = new();
    private readonly Mock<IInstituicaoViewModelMapper> _mapper = new();
    private readonly InstituicaoController _controller;

    public InstituicaoControllerTests()
    {
        _controller = new InstituicaoController(
            _consulta.Object,
            _comando.Object,
            _mapper.Object);

        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };
    }

    [Fact]
    [Trait("Id", "T-C1")]
    public async Task Index_ComInstituicoes_RetornaViewComViewModel()
    {
        IReadOnlyList<Instituicao> entidades =
            new[] { NovaInstituicao(1, "Instituto A") };

        InstituicaoIndexViewModel viewModel = new();

        _consulta
            .Setup(servico => servico.ListarAsync(
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(entidades);

        _mapper
            .Setup(mapper => mapper.ParaIndex(entidades))
            .Returns(viewModel);

        IActionResult resultado =
            await _controller.Index(CancellationToken.None);

        ViewResult view = Assert.IsType<ViewResult>(resultado);
        Assert.Same(viewModel, view.Model);
    }

    [Fact]
    [Trait("Id", "T-C1")]
    public async Task Index_SemInstituicoes_RetornaViewValida()
    {
        IReadOnlyList<Instituicao> entidades =
            Array.Empty<Instituicao>();

        InstituicaoIndexViewModel viewModel = new();

        _consulta
            .Setup(servico => servico.ListarAsync(
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(entidades);

        _mapper
            .Setup(mapper => mapper.ParaIndex(entidades))
            .Returns(viewModel);

        IActionResult resultado =
            await _controller.Index(CancellationToken.None);

        Assert.IsType<ViewResult>(resultado);
    }

    [Fact]
    [Trait("Id", "T-C2")]
    public async Task CreateGet_RetornaViewIndexComFormulario()
    {
        IReadOnlyList<Instituicao> entidades =
            Array.Empty<Instituicao>();

        InstituicaoIndexViewModel viewModel = new();

        _consulta
            .Setup(servico => servico.ListarAsync(
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(entidades);

        _mapper
            .Setup(mapper => mapper.ParaIndex(entidades))
            .Returns(viewModel);

        IActionResult resultado =
            await _controller.Create(CancellationToken.None);

        ViewResult view = Assert.IsType<ViewResult>(resultado);
        Assert.Equal("Index", view.ViewName);
        Assert.Same(viewModel, view.Model);
    }

    [Fact]
    [Trait("Id", "T-C3")]
    public async Task CreatePost_Valido_RedirecionaEChamaServico()
    {
        InstituicaoIndexViewModel formulario = new()
        {
            NovaInstituicao = new()
            {
                Nome = "Instituto A",
                Endereco = "Rua A"
            }
        };

        Instituicao entidade = NovaInstituicao(1, "Instituto A");

        _mapper
            .Setup(mapper => mapper.ParaEntidade(
                formulario.NovaInstituicao))
            .Returns(entidade);

        _comando
            .Setup(servico => servico.CriarAsync(
                entidade,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(Resultado<Instituicao>.Ok(entidade));

        IActionResult resultado = await _controller.Create(
            formulario,
            CancellationToken.None);

        RedirectToActionResult redirect =
            Assert.IsType<RedirectToActionResult>(resultado);

        Assert.Equal("Index", redirect.ActionName);

        _comando.Verify(
            servico => servico.CriarAsync(
                entidade,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    [Trait("Id", "T-C4")]
    public async Task CreatePost_ModelStateInvalido_RetornaMesmoViewModelSemCriar()
    {
        InstituicaoIndexViewModel formulario = new();

        PrepararIndexVazio();

        _controller.ModelState.AddModelError("Nome", "Inválido.");

        IActionResult resultado = await _controller.Create(
            formulario,
            CancellationToken.None);

        ViewResult view = Assert.IsType<ViewResult>(resultado);

        Assert.Same(formulario, view.Model);

        _comando.Verify(
            servico => servico.CriarAsync(
                It.IsAny<Instituicao>(),
                It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    [Trait("Id", "T-C5")]
    public async Task CreatePost_ServicoRetornaErro_CopiaErroParaModelState()
    {
        InstituicaoIndexViewModel formulario = new()
        {
            NovaInstituicao = new()
            {
                Nome = "Instituto A",
                Endereco = "Rua A"
            }
        };

        Instituicao entidade = NovaInstituicao(1, "Instituto A");

        _mapper
            .Setup(mapper => mapper.ParaEntidade(
                formulario.NovaInstituicao))
            .Returns(entidade);

        _comando
            .Setup(servico => servico.CriarAsync(
                entidade,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(Resultado<Instituicao>.Falha(
                new[] { "Nome já cadastrado." }));

        PrepararIndexVazio();

        IActionResult resultado = await _controller.Create(
            formulario,
            CancellationToken.None);

        Assert.IsType<ViewResult>(resultado);
        Assert.True(_controller.ModelState.ContainsKey(string.Empty));
        Assert.Contains(
            _controller.ModelState[string.Empty]!,
            erro => erro.ErrorMessage == "Nome já cadastrado.");
    }

    [Fact]
    [Trait("Id", "T-C6")]
    public async Task EditGet_InstituicaoExiste_RetornaView()
    {
        Instituicao entidade = NovaInstituicao(1, "Instituto A");
        InstituicaoEdicaoViewModel viewModel = new();

        _consulta
            .Setup(servico => servico.ObterPorIdAsync(
                1,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(entidade);

        _mapper
            .Setup(mapper => mapper.ParaEdicao(entidade))
            .Returns(viewModel);

        IActionResult resultado =
            await _controller.Edit(1, CancellationToken.None);

        ViewResult view = Assert.IsType<ViewResult>(resultado);
        Assert.Same(viewModel, view.Model);
    }

    [Fact]
    [Trait("Id", "T-C7")]
    public async Task EditGet_InstituicaoNaoExiste_RetornaNotFound()
    {
        _consulta
            .Setup(servico => servico.ObterPorIdAsync(
                999,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Instituicao?)null);

        IActionResult resultado =
            await _controller.Edit(999, CancellationToken.None);

        Assert.IsType<NotFoundResult>(resultado);
    }

    [Fact]
    [Trait("Id", "T-C8")]
    public async Task EditPost_Valido_Redireciona()
    {
        Instituicao existente = NovaInstituicao(1, "Instituto A");

        InstituicaoEdicaoViewModel formulario = new()
        {
            InstituicaoID = 1,
            Nome = "Instituto Atualizado",
            Endereco = "Rua B"
        };

        Instituicao entidadeAtualizada =
            NovaInstituicao(1, "Instituto Atualizado");

        _consulta
            .Setup(servico => servico.ObterPorIdAsync(
                1,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(existente);

        _mapper
            .Setup(mapper => mapper.ParaEntidade(formulario))
            .Returns(entidadeAtualizada);

        _comando
            .Setup(servico => servico.AtualizarAsync(
                entidadeAtualizada,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(
                Resultado<Instituicao>.Ok(entidadeAtualizada));

        IActionResult resultado = await _controller.Edit(
            formulario,
            CancellationToken.None);

        RedirectToActionResult redirect =
            Assert.IsType<RedirectToActionResult>(resultado);

        Assert.Equal("Index", redirect.ActionName);
    }

    [Fact]
    [Trait("Id", "T-C9")]
    public async Task EditPost_ModelStateInvalido_RetornaMesmoViewModel()
    {
        InstituicaoEdicaoViewModel formulario = new()
        {
            InstituicaoID = 1
        };

        _controller.ModelState.AddModelError("Nome", "Inválido.");

        IActionResult resultado = await _controller.Edit(
            formulario,
            CancellationToken.None);

        ViewResult view = Assert.IsType<ViewResult>(resultado);

        Assert.Same(formulario, view.Model);
    }

    [Fact]
    [Trait("Id", "T-C10")]
    public async Task EditPost_InstituicaoNaoExiste_RetornaNotFound()
    {
        InstituicaoEdicaoViewModel formulario = new()
        {
            InstituicaoID = 999,
            Nome = "Instituto A",
            Endereco = "Rua A"
        };

        _consulta
            .Setup(servico => servico.ObterPorIdAsync(
                999,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Instituicao?)null);

        IActionResult resultado = await _controller.Edit(
            formulario,
            CancellationToken.None);

        Assert.IsType<NotFoundResult>(resultado);
    }

    [Fact]
    [Trait("Id", "T-C11")]
    public async Task Details_InstituicaoExiste_RetornaView()
    {
        Instituicao entidade = NovaInstituicao(1, "Instituto A");
        InstituicaoItemViewModel viewModel = new();

        _consulta
            .Setup(servico => servico.ObterPorIdAsync(
                1,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(entidade);

        _mapper
            .Setup(mapper => mapper.ParaItem(entidade))
            .Returns(viewModel);

        IActionResult resultado =
            await _controller.Details(1, CancellationToken.None);

        ViewResult view = Assert.IsType<ViewResult>(resultado);
        Assert.Same(viewModel, view.Model);
    }

    [Fact]
    [Trait("Id", "T-C12")]
    public async Task Details_InstituicaoNaoExiste_RetornaNotFound()
    {
        _consulta
            .Setup(servico => servico.ObterPorIdAsync(
                999,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Instituicao?)null);

        IActionResult resultado =
            await _controller.Details(999, CancellationToken.None);

        Assert.IsType<NotFoundResult>(resultado);
    }

    [Fact]
    [Trait("Id", "T-C13")]
    public async Task DeleteGet_InstituicaoExiste_RetornaView()
    {
        Instituicao entidade = NovaInstituicao(1, "Instituto A");
        InstituicaoItemViewModel viewModel = new();

        _consulta
            .Setup(servico => servico.ObterPorIdAsync(
                1,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(entidade);

        _mapper
            .Setup(mapper => mapper.ParaItem(entidade))
            .Returns(viewModel);

        IActionResult resultado =
            await _controller.Delete(1, CancellationToken.None);

        ViewResult view = Assert.IsType<ViewResult>(resultado);
        Assert.Same(viewModel, view.Model);
    }

    [Fact]
    [Trait("Id", "T-C14")]
    public async Task DeleteGet_InstituicaoNaoExiste_RetornaNotFound()
    {
        _consulta
            .Setup(servico => servico.ObterPorIdAsync(
                999,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Instituicao?)null);

        IActionResult resultado =
            await _controller.Delete(999, CancellationToken.None);

        Assert.IsType<NotFoundResult>(resultado);
    }

    [Fact]
    [Trait("Id", "T-C15")]
    public async Task DeletePost_InstituicaoExiste_RedirecionaEExclui()
    {
        Instituicao entidade = NovaInstituicao(1, "Instituto A");

        _consulta
            .Setup(servico => servico.ObterPorIdAsync(
                1,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(entidade);

        _comando
            .Setup(servico => servico.ExcluirAsync(
                1,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(Resultado<bool>.Ok(true));

        IActionResult resultado = await _controller.DeleteConfirmed(
            1,
            CancellationToken.None);

        RedirectToActionResult redirect =
            Assert.IsType<RedirectToActionResult>(resultado);

        Assert.Equal("Index", redirect.ActionName);

        _comando.Verify(
            servico => servico.ExcluirAsync(
                1,
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    [Trait("Id", "T-C16")]
    public async Task DeletePost_InstituicaoNaoExiste_RetornaNotFound()
    {
        _consulta
            .Setup(servico => servico.ObterPorIdAsync(
                999,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((Instituicao?)null);

        IActionResult resultado = await _controller.DeleteConfirmed(
            999,
            CancellationToken.None);

        Assert.IsType<NotFoundResult>(resultado);
    }

    private void PrepararIndexVazio()
    {
        IReadOnlyList<Instituicao> entidades =
            Array.Empty<Instituicao>();

        _consulta
            .Setup(servico => servico.ListarAsync(
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(entidades);

        _mapper
            .Setup(mapper => mapper.ParaIndex(entidades))
            .Returns(new InstituicaoIndexViewModel());
    }

    private static Instituicao NovaInstituicao(long id, string nome) =>
        new()
        {
            InstituicaoID = id,
            Nome = nome,
            Endereco = "Rua A"
        };
}

public sealed class ProtecaoPostInstituicaoControllerTests
{
    [Fact]
    [Trait("Id", "T-C17")]
    public void TodasAsAcoesPost_TemHttpPostEAntiforgery()
    {
        Type controllerType = typeof(InstituicaoController);

        var acoesPost = controllerType
            .GetMethods()
            .Where(metodo =>
                metodo.GetCustomAttributes(
                    typeof(HttpPostAttribute),
                    inherit: true).Length > 0)
            .ToArray();

        Assert.NotEmpty(acoesPost);

        foreach (var acao in acoesPost)
        {
            Assert.NotEmpty(acao.GetCustomAttributes(
                typeof(ValidateAntiForgeryTokenAttribute),
                inherit: true));
        }
    }
}