using Aplicação_SOLID.Interfaces;
using Aplicação_SOLID.Models;
using Aplicação_SOLID.ViewModels;

namespace Aplicação_SOLID.Services;

public sealed class DepartamentoViewModelMapper
    : IDepartamentoViewModelMapper
{
    public DepartamentoIndexViewModel ParaIndex(
        IReadOnlyList<Departamento> departamentos) =>
        new()
        {
            Departamentos = departamentos.Select(ParaItem).ToArray()
        };

    public Departamento ParaEntidade(
        DepartamentoCadastroViewModel viewModel) =>
        new()
        {
            Nome = viewModel.Nome
        };

    public DepartamentoItemViewModel ParaItem(
        Departamento departamento) =>
        new()
        {
            DepartamentoID = departamento.DepartamentoID,
            Nome = departamento.Nome
        };
}