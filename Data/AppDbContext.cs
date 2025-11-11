using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ControleBiblioteca.Models;

namespace ControleBiblioteca.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Categoria> Categorias { get; set; } = default!;
        public DbSet<Aluno> Alunos { get; set; } = default!;
        public DbSet<Emprestimo> Emprestimos { get; set; } = default!;
        public DbSet<Livro> Livros { get; set; } = default!;
    }
}
