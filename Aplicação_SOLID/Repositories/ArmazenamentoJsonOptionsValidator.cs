using Microsoft.Extensions.Options;

namespace Aplicação_SOLID.Repositories;

public sealed class ArmazenamentoJsonOptionsValidator
    : IValidateOptions<ArmazenamentoJsonOptions>
{
    public ValidateOptionsResult Validate(
        string? name,
        ArmazenamentoJsonOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.Diretorio))
        {
            return ValidateOptionsResult.Fail(
                "A configuração ArmazenamentoJson:Diretorio não pode estar vazia.");
        }

        try
        {
            _ = Path.GetFullPath(options.Diretorio);
        }
        catch (Exception ex) when (
            ex is ArgumentException
            or NotSupportedException
            or PathTooLongException)
        {
            return ValidateOptionsResult.Fail(
                "A configuração ArmazenamentoJson:Diretorio contém um caminho inválido.");
        }

        return ValidateOptionsResult.Success;
    }
}