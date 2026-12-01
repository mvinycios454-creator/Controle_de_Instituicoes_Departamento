using Aplicação_SOLID.Interfaces;
using Aplicação_SOLID.Models;
using Aplicação_SOLID.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Aplicação_SOLID.Controllers;

public sealed class DepartamentoController : Controller
{
    private readonly IDepartamentoConsultaService _consulta;
    private readonly IDepartamentoComandoService _comando;
    private readonly IDepartamentoViewModelMapper _mapper;

    public DepartamentoController(
        IDepartamentoConsultaService consulta,
        IDepartamentoComandoService comando,
        IDepartamentoViewModelMapper mapper)
    {
        _consulta = consulta;
        _comando = comando;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        CancellationToken cancellationToken)
    {
        IReadOnlyList<Departamento> departamentos =
            await _consulta.ListarAsync(cancellationToken);

        return View(_mapper.ParaIndex(departamentos));
    }

    [HttpGet]
    public async Task<IActionResult> Create(
    CancellationToken cancellationToken)
    {
        IReadOnlyList<Departamento> departamentos =
            await _consulta.ListarAsync(cancellationToken);

        return View("Index", _mapper.ParaIndex(departamentos));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        DepartamentoIndexViewModel viewModel,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return await RecarregarIndexAsync(viewModel, cancellationToken);
        }

        Departamento entidade =
            _mapper.ParaEntidade(viewModel.NovoDepartamento);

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
        Departamento? departamento =
            await _consulta.ObterPorIdAsync(id, cancellationToken);

        if (departamento is null)
        {
            return NotFound();
        }

        return View(_mapper.ParaEdicao(departamento));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        DepartamentoEdicaoViewModel viewModel,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(viewModel);
        }

        Departamento? existente =
            await _consulta.ObterPorIdAsync(
                viewModel.DepartamentoID,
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
        Departamento? departamento =
            await _consulta.ObterPorIdAsync(id, cancellationToken);

        return departamento is null
            ? NotFound()
            : View(_mapper.ParaItem(departamento));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(
        long id,
        CancellationToken cancellationToken)
    {
        Departamento? departamento =
            await _consulta.ObterPorIdAsync(id, cancellationToken);

        return departamento is null
            ? NotFound()
            : View(_mapper.ParaItem(departamento));
    }

    [HttpPost]
    [ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(
        [FromForm(Name = "DepartamentoID")] long id,
        CancellationToken cancellationToken)
    {
        Departamento? departamento =
            await _consulta.ObterPorIdAsync(id, cancellationToken);

        if (departamento is null)
        {
            return NotFound();
        }

        var resultado = await _comando.ExcluirAsync(
            id,
            cancellationToken);

        if (!resultado.Sucesso)
        {
            AdicionarErros(resultado.Erros);
            return View(_mapper.ParaItem(departamento));
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task<IActionResult> RecarregarIndexAsync(
        DepartamentoIndexViewModel viewModel,
        CancellationToken cancellationToken)
    {
        IReadOnlyList<Departamento> departamentos =
            await _consulta.ListarAsync(cancellationToken);

        viewModel.Departamentos =
            _mapper.ParaIndex(departamentos).Departamentos;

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