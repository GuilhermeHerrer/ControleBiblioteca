using System.ComponentModel.DataAnnotations;

namespace ControleBiblioteca.Models;

public class Aluno
{
    public int Id { get; set; }
    [Required(ErrorMessage = "O campo nome é obrigatório.")]
    [RegularExpression(@"^[a-zA-Z]+$", ErrorMessage = "O campo deve conter apenas letras.")]
    [StringLength(100, MinimumLength = 1, ErrorMessage = "O nome deve ter entre 1 e 100 letras.")]
    public string Nome { get; set; }

    [Display(Name = "Matrícula")]
    [Required(ErrorMessage = "O campo matrícula é obrigatório.")]
    [RegularExpression(@"^\d+$", ErrorMessage = "O campo deve conter apenas números.")]
    [StringLength(4, MinimumLength = 1, ErrorMessage = "A matrícula deve ter entre 1 e 4 dígitos.")]
    public string Matricula { get; set; }

}
