using System.ComponentModel.DataAnnotations;

namespace ControleBiblioteca.Models;

public class Emprestimo
{
    public int Id { get; set; }
    [Display(Name = "Data de Empréstimo")]
    [Required(ErrorMessage = "O campo data de empréstimo deve ser preenchido.")]
    public DateTime DataEmprestimo { get; set; }
    [Display(Name = "Data de Devolução")]
    public DateTime? DataDevolucao { get; set; }

    // Fk Aluno
    [Display(Name = "Aluno")]
    public int AlunoId { get; set; }
    public Aluno? Aluno { get; set; }

    // Fk Livro

    [Display(Name = "Livro")]
    public int LivroId { get; set; }
    public Livro? Livro { get; set; }

    public bool Ativo { get; set; } = true;
}
