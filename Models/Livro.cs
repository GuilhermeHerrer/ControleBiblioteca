using System.ComponentModel.DataAnnotations;

namespace ControleBiblioteca.Models;

public class Livro
{
    public int Id { get; set; }
    [Required(ErrorMessage = "O campo nome é obrigatório.")]
    [StringLength(100, MinimumLength = 1, ErrorMessage = "O nome deve ter entre 1 e 100 letras.")]
    public string Nome { get; set; }
    [Required(ErrorMessage = "O campo autor é obrigatório.")]
    [StringLength(100, MinimumLength = 1, ErrorMessage = "O campo autor deve ter entre 1 e 100 letras.")]
    public string Autor { get; set; }
    [Display(Name = "Ano de Publicação")]
    [Required]
    public int AnoPublicacao { get; set; }
    public int Estoque { get; set; }

    [Display(Name = "Categoria")]
    public int CategoriaId { get; set; }
    public Categoria? Categoria { get; set; }
}