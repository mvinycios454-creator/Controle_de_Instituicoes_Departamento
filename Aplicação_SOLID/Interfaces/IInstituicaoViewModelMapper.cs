using Aplicação_SOLID.Models;
using Aplicação_SOLID.ViewModels;

namespace Aplicação_SOLID.Interfaces;

public interface IInstituicaoViewModelMapper
{
    InstituicaoIndexViewModel ParaIndex(
        IReadOnlyList<Instituicao> instituicoes);

    Instituicao ParaEntidade(
        InstituicaoCadastroViewModel viewModel);

    InstituicaoItemViewModel ParaItem(Instituicao instituicao);
}