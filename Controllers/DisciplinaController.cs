using Academico.Models;
using Academico.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Academico.Controllers;

public class DisciplinaController : Controller
{
    readonly IDisciplinaRepository _disciplinaRepository;
    readonly AcademicoContext _context;

    public DisciplinaController(
        IDisciplinaRepository disciplinaRepository,
        AcademicoContext context)
    {
        _disciplinaRepository = disciplinaRepository;
        _context = context;
    }

    // LISTAR DISCIPLINAS
    public async Task<IActionResult> Index()
    {
        var disciplinas = await _context.Disciplina
            .Include(x => x.Curso)
            .Include(x => x.AlunoDisciplinas!)
            .ThenInclude(x => x.Aluno)
            .ToListAsync();

        return View(disciplinas);
    }

    // ABRIR TELA CADASTRO
    public async Task<IActionResult> CriarDisciplina()
    {
        ViewBag.Cursos = new SelectList(
            await _context.Curso.ToListAsync(),
            "Id",
            "Nome"
        );

        return View();
    }

    // CADASTRAR DISCIPLINA
    [HttpPost]
    public async Task<IActionResult> CriarDisciplina(
        Disciplina disciplina)
    {
        await _context.Disciplina.AddAsync(disciplina);

        await _context.SaveChangesAsync();

        TempData["Tipo"] = "success";

        TempData["Mensagem"] =
            "Disciplina cadastrada com sucesso!";

        return RedirectToAction("Index");
    }

    // EXCLUIR DISCIPLINA
    public async Task<IActionResult> ExcluirDisciplina(int id)
    {
        var disciplina = await _context.Disciplina
            .FindAsync(id);

        if (disciplina != null)
        {
            _context.Disciplina.Remove(disciplina);

            await _context.SaveChangesAsync();
        }

        return RedirectToAction("Index");
    }
}