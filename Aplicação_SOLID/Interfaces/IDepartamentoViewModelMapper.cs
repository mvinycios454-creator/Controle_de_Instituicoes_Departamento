using Aplicação_SOLID.Models;
using Aplicação_SOLID.ViewModels;

namespace Aplicação_SOLID.Interfaces;

public interface IDepartamentoViewModelMapper
{
    DepartamentoIndexViewModel ParaIndex(
        IReadOnlyList<Departamento> departamentos);

    Departamento ParaEntidade(
        DepartamentoCadastroViewModel viewModel);

    DepartamentoItemViewModel ParaItem(Departamento departamento);
}