using System.ComponentModel.DataAnnotations;

namespace Aplicação_SOLID.ViewModels;

public sealed class DepartamentoIndexViewModel
{
    public DepartamentoCadastroViewModel NovoDepartamento { get; set; }
        = new();

    public IReadOnlyList<DepartamentoItemViewModel> Departamentos { get; set; }
        = Array.Empty<DepartamentoItemViewModel>();
}

public sealed class DepartamentoCadastroViewModel
{
    [Required(ErrorMessage = "Informe o nome do departamento.")]
    [StringLength(100, ErrorMessage = "O nome pode ter no máximo 100 caracteres.")]
    public string Nome { get; set; } = string.Empty;
}

public sealed class DepartamentoItemViewModel
{
    public long DepartamentoID { get; set; }

    public string Nome { get; set; } = string.Empty;
}