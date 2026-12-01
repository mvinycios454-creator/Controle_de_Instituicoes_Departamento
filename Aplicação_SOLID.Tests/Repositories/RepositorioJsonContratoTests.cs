using Aplicação_SOLID.Models;
using Aplicação_SOLID.Repositories;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Moq;

namespace Aplicação_SOLID.Tests.Repositories;

public abstract class RepositorioJsonContratoTests<T>
    : RepositorioContratoTests<T>
    where T : class
{
    protected abstract long? ObterIdDaEntidade(T entidade);

    protected override ContextoRepositorio<T> CriarContexto()
    {
        string raizTemporaria = Path.Combine(
            Path.GetTempPath(),
            $"ContratoJson-{Guid.NewGuid():N}");

        Directory.CreateDirectory(raizTemporaria);

        Mock<IHostEnvironment> ambiente = new();
        ambiente.SetupGet(item => item.ContentRootPath)
            .Returns(raizTemporaria);

        TestLogger<RepositorioJson<T>> logger = new();

        RepositorioJson<T> repositorio = new(
            Options.Create(new ArmazenamentoJsonOptions
            {
                Diretorio = "dados"
            }),
            ambiente.Object,
            logger,
            "itens.json",
            ObterIdDaEntidade);

        return new ContextoRepositorio<T>(
            repositorio,
            () =>
            {
                if (Directory.Exists(raizTemporaria))
                {
                    Directory.Delete(raizTemporaria, recursive: true);
                }
            });
    }
}

public sealed class InstituicaoJsonContratoTests
    : RepositorioJsonContratoTests<Instituicao>
{
    protected override Instituicao CriarEntidade(long id, string nome) =>
        new()
        {
            InstituicaoID = id,
            Nome = nome,
            Endereco = "Rua A"
        };

    protected override long? ObterId(Instituicao entidade) =>
        entidade.InstituicaoID;

    protected override string ObterNome(Instituicao entidade) =>
        entidade.Nome;

    protected override long? ObterIdDaEntidade(Instituicao entidade) =>
        entidade.InstituicaoID;
}

public sealed class DepartamentoJsonContratoTests
    : RepositorioJsonContratoTests<Departamento>
{
    protected override Departamento CriarEntidade(long id, string nome) =>
        new()
        {
            DepartamentoID = id,
            Nome = nome
        };

    protected override long? ObterId(Departamento entidade) =>
        entidade.DepartamentoID;

    protected override string ObterNome(Departamento entidade) =>
        entidade.Nome;

    protected override long? ObterIdDaEntidade(Departamento entidade) =>
        entidade.DepartamentoID;
}