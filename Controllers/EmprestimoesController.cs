using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ControleBiblioteca.Data;
using ControleBiblioteca.Models;

namespace ControleBiblioteca.Controllers
{
    public class EmprestimoesController : Controller
    {
        private readonly AppDbContext _context;

        public EmprestimoesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Emprestimoes
        public async Task<IActionResult> Index()
        {
            var appDbContext = _context.Emprestimos.Include(e => e.Aluno).Include(e => e.Livro).Where(e => e.Ativo);
            return View(await appDbContext.ToListAsync());
        }

        // GET: Emprestimoes/Create
        public IActionResult Create()
        {
            ViewData["AlunoId"] = new SelectList(_context.Alunos, "Id", "Nome");
            ViewData["LivroId"] = new SelectList(_context.Livros, "Id", "Nome");
            return View();
        }

        // POST: Emprestimoes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,DataEmprestimo,DataDevolucao,AlunoId,LivroId")] Emprestimo emprestimo)
        {
            if (emprestimo.DataEmprestimo > DateTime.Now)
            {
                ModelState.AddModelError("", "A data de empréstimo não pode ser maior que a data atual.");
            }

            if (ModelState.IsValid)
            {
                var livro = await _context.Livros.FindAsync(emprestimo.LivroId);


                if (livro.Estoque < 1)
                {
                    ModelState.AddModelError("", $"O livro {livro.Nome} está indisponível para empréstimo.");
                }
                else
                {
                    // Diminui estoque
                    livro.Estoque--;
                    _context.Update(livro);
                    _context.Add(emprestimo); await _context.SaveChangesAsync();
                    return RedirectToAction("Index");
                }
            }
            ViewData["AlunoId"] = new SelectList(_context.Alunos, "Id", "Nome", emprestimo.AlunoId);
            ViewData["LivroId"] = new SelectList(_context.Livros, "Id", "Nome", emprestimo.LivroId);
            return View(emprestimo);
        }

        // GET: Emprestimoes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var emprestimo = await _context.Emprestimos.FindAsync(id);
            if (emprestimo == null)
            {
                return NotFound();
            }
            ViewData["AlunoId"] = new SelectList(_context.Alunos, "Id", "Nome", emprestimo.AlunoId);
            ViewData["LivroId"] = new SelectList(_context.Livros, "Id", "Nome", emprestimo.LivroId);
            return View(emprestimo);
        }

        // POST: Emprestimoes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,DataEmprestimo,DataDevolucao,AlunoId,LivroId")] Emprestimo emprestimo)
        {

            if (id != emprestimo.Id)
            {
                return NotFound();
            }

            if (emprestimo.DataEmprestimo > DateTime.Now)
            {
                ModelState.AddModelError("", "A data de empréstimo não pode ser maior que a data atual.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(emprestimo);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EmprestimoExists(emprestimo.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["AlunoId"] = new SelectList(_context.Alunos, "Id", "Nome", emprestimo.AlunoId);
            ViewData["LivroId"] = new SelectList(_context.Livros, "Id", "Nome", emprestimo.LivroId);
            return View(emprestimo);
        }

        // GET: Emprestimoes/Delete/5
        public async Task<IActionResult> Devolver(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var emprestimo = await _context.Emprestimos
                .Include(e => e.Aluno)
                .Include(e => e.Livro)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (emprestimo == null)
            {
                return NotFound();
            }

            return View(emprestimo);
        }

        // POST: Emprestimoes/Delete/5
        [HttpPost, ActionName("Devolver")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DevolverConfirmed(int id)
        {
            var emprestimo = await _context.Emprestimos.FindAsync(id);
            if (emprestimo != null)
            {
                var livro = await _context.Livros.FindAsync(emprestimo.LivroId);
                if (livro != null)
                {
                    livro.Estoque++;
                    _context.Update(livro);
                }
                emprestimo.Ativo = false;
                emprestimo.DataDevolucao = DateTime.Now;
                _context.Update(emprestimo);

            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool EmprestimoExists(int id)
        {
            return _context.Emprestimos.Any(e => e.Id == id);
        }
    }
}
