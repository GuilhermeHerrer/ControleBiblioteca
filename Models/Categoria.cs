using System.ComponentModel.DataAnnotations;

namespace ControleBiblioteca.Models;

public class Categoria
{
    public int Id { get; set; }
    [RegularExpression(@"^[a-zA-Z]+$", ErrorMessage = "O campo deve conter apenas letras.")]
    [Required(ErrorMessage = "O campo nome é obrigatório.")]
    [StringLength(100, MinimumLength = 1, ErrorMessage = "O nome deve ter entre 1 e 100 letras.")]
    public string Nome { get; set; }
}

