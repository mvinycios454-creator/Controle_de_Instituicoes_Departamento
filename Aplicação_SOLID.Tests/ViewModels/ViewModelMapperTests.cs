using Aplicação_SOLID.Models;
using Aplicação_SOLID.Services;
using Aplicação_SOLID.ViewModels;

namespace Aplicação_SOLID.Tests.ViewModels;

public sealed class ViewModelMapperTests
{
    [Fact]
    [Trait("Id", "T-S14")]
    public void InstituicaoMapper_ConverteEntidadeEmItemViewModel()
    {
        InstituicaoViewModelMapper mapper = new();

        InstituicaoItemViewModel resultado = mapper.ParaItem(
            new Instituicao
            {
                InstituicaoID = 4,
                Nome = "Instituto A",
                Endereco = "Rua A"
            });

        Assert.Equal(4, resultado.InstituicaoID);
        Assert.Equal("Instituto A", resultado.Nome);
        Assert.Equal("Rua A", resultado.Endereco);
    }

    [Fact]
    [Trait("Id", "T-S14")]
    public void InstituicaoMapper_ConverteCadastroViewModelEmEntidade()
    {
        InstituicaoViewModelMapper mapper = new();

        Instituicao resultado = mapper.ParaEntidade(
            new InstituicaoCadastroViewModel
            {
                Nome = "Instituto A",
                Endereco = "Rua A"
            });

        Assert.Equal("Instituto A", resultado.Nome);
        Assert.Equal("Rua A", resultado.Endereco);
    }

    [Fact]
    [Trait("Id", "T-S14")]
    public void DepartamentoMapper_ConverteEntidadeEmItemViewModel()
    {
        DepartamentoViewModelMapper mapper = new();

        DepartamentoItemViewModel resultado = mapper.ParaItem(
            new Departamento
            {
                DepartamentoID = 8,
                Nome = "Engenharia"
            });

        Assert.Equal(8, resultado.DepartamentoID);
        Assert.Equal("Engenharia", resultado.Nome);
    }

    [Fact]
    [Trait("Id", "T-S14")]
    public void DepartamentoMapper_ConverteCadastroViewModelEmEntidade()
    {
        DepartamentoViewModelMapper mapper = new();

        Departamento resultado = mapper.ParaEntidade(
            new DepartamentoCadastroViewModel
            {
                Nome = "Engenharia"
            });

        Assert.Equal("Engenharia", resultado.Nome);
    }

    [Fact]
    [Trait("Id", "T-S15")]
    public void ViewModelsDeCadastro_NaoExpoemIdsInternos()
    {
        string[] propriedadesInstituicao =
            typeof(InstituicaoCadastroViewModel)
                .GetProperties()
                .Select(propriedade => propriedade.Name)
                .ToArray();

        string[] propriedadesDepartamento =
            typeof(DepartamentoCadastroViewModel)
                .GetProperties()
                .Select(propriedade => propriedade.Name)
                .ToArray();

        Assert.DoesNotContain(
            nameof(Instituicao.InstituicaoID),
            propriedadesInstituicao);

        Assert.DoesNotContain(
            nameof(Departamento.DepartamentoID),
            propriedadesDepartamento);
    }
}