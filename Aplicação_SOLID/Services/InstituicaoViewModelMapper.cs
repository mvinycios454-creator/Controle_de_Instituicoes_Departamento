using Aplicação_SOLID.Interfaces;
using Aplicação_SOLID.Models;
using Aplicação_SOLID.ViewModels;

namespace Aplicação_SOLID.Services;

public sealed class InstituicaoViewModelMapper
    : IInstituicaoViewModelMapper
{
    public InstituicaoIndexViewModel ParaIndex(
        IReadOnlyList<Instituicao> instituicoes) =>
        new()
        {
            Instituicoes = instituicoes.Select(ParaItem).ToArray()
        };

    public Instituicao ParaEntidade(
        InstituicaoCadastroViewModel viewModel) =>
        new()
        {
            Nome = viewModel.Nome,
            Endereco = viewModel.Endereco
        };

    public InstituicaoItemViewModel ParaItem(
        Instituicao instituicao) =>
        new()
        {
            InstituicaoID = instituicao.InstituicaoID,
            Nome = instituicao.Nome,
            Endereco = instituicao.Endereco
        };
}