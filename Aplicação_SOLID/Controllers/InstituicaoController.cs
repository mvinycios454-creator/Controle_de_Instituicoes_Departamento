using Aplicação_SOLID.Interfaces;
using Aplicação_SOLID.Models;
using Aplicação_SOLID.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Aplicação_SOLID.Controllers;

public sealed class InstituicaoController : Controller
{
    private readonly IInstituicaoConsultaService _consulta;
    private readonly IInstituicaoComandoService _comando;
    private readonly IInstituicaoViewModelMapper _mapper;

    public InstituicaoController(
        IInstituicaoConsultaService consulta,
        IInstituicaoComandoService comando,
        IInstituicaoViewModelMapper mapper)
    {
        _consulta = consulta;
        _comando = comando;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        CancellationToken cancellationToken)
    {
        IReadOnlyList<Instituicao> instituicoes =
            await _consulta.ListarAsync(cancellationToken);

        return View(_mapper.ParaIndex(instituicoes));
    }
    o p
    [HttpGet]
    public async Task<IActionResult> Create(
    CancellationToken cancellationToken)
    {
        IReadOnlyList<Instituicao> instituicoes =
            await _consulta.ListarAsync(cancellationToken);

        return View("Index", _mapper.ParaIndex(instituicoes));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        InstituicaoIndexViewModel viewModel,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return await RecarregarIndexAsync(viewModel, cancellationToken);
        }

        Instituicao entidade =
            _mapper.ParaEntidade(viewModel.NovaInstituicao);

        var resultado = await _comando.CriarAsync(
            entidade,
            cancellationToken);

        if (!resultado.Sucesso)
        {
            AdicionarErros(resultado.Erros);
            return await RecarregarIndexAsync(viewModel, cancellationToken);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(
        long id,
        CancellationToken cancellationToken)
    {
        Instituicao? instituicao =
            await _consulta.ObterPorIdAsync(id, cancellationToken);

        if (instituicao is null)
        {
            return NotFound();
        }

        return View(_mapper.ParaEdicao(instituicao));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        InstituicaoEdicaoViewModel viewModel,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(viewModel);
        }

        if (viewModel.InstituicaoID is null)
        {
            return NotFound();
        }

        Instituicao? existente = await _consulta.ObterPorIdAsync(
            viewModel.InstituicaoID.Value,
            cancellationToken);

        if (existente is null)
        {
            return NotFound();
        }

        var resultado = await _comando.AtualizarAsync(
            _mapper.ParaEntidade(viewModel),
            cancellationToken);

        if (!resultado.Sucesso)
        {
            AdicionarErros(resultado.Erros);
            return View(viewModel);
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Details(
        long id,
        CancellationToken cancellationToken)
    {
        Instituicao? instituicao =
            await _consulta.ObterPorIdAsync(id, cancellationToken);

        return instituicao is null
            ? NotFound()
            : View(_mapper.ParaItem(instituicao));
    }

    [HttpGet]
    public async Task<IActionResult> DeleteConfirmed(
        [FromForm(Name = "InstituicaoID")] long id,
        CancellationToken cancellationToken)
    {
        Instituicao? instituicao =
            await _consulta.ObterPorIdAsync(id, cancellationToken);

        return instituicao is null
            ? NotFound()
            : View(_mapper.ParaItem(instituicao));
    }

    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(
        long id,
        CancellationToken cancellationToken)
    {
        Instituicao? instituicao =
            await _consulta.ObterPorIdAsync(id, cancellationToken);

        if (instituicao is null)
        {
            return NotFound();
        }

        var resultado = await _comando.ExcluirAsync(
            id,
            cancellationToken);

        if (!resultado.Sucesso)
        {
            AdicionarErros(resultado.Erros);
            return View(_mapper.ParaItem(instituicao));
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task<IActionResult> RecarregarIndexAsync(
        InstituicaoIndexViewModel viewModel,
        CancellationToken cancellationToken)
    {
        IReadOnlyList<Instituicao> instituicoes =
            await _consulta.ListarAsync(cancellationToken);

        viewModel.Instituicoes =
            _mapper.ParaIndex(instituicoes).Instituicoes;

        return View("Index", viewModel);
    }

    private void AdicionarErros(IEnumerable<string> erros)
    {
        foreach (string erro in erros)
        {
            ModelState.AddModelError(string.Empty, erro);
        }
    }
}