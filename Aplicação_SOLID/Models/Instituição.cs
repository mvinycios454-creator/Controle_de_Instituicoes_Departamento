namespace Aplicação_SOLID.Models;

public sealed class Instituicao
{
    public long? InstituicaoID { get; set; }

    public string Nome { get; set; } = string.Empty;

    public string Endereco { get; set; } = string.Empty;
}