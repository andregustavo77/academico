using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Academico.Models;
using Academico.Repositories;

namespace Academico.Controllers;

public class ProfessorController : Controller
{
    readonly IProfessorRepository _professorRepository;
    readonly AcademicoContext _context;

    public ProfessorController(
        IProfessorRepository professorRepository,
        AcademicoContext context)
    {
        _professorRepository = professorRepository;
        _context = context;
    }

    // LISTAR
    public async Task<IActionResult> Professores()
    {
        var professores = await _context.Professor
            .Include(x => x.Curso)
            .Include(x => x.ProfessorDisciplinas!)
            .ThenInclude(x => x.Disciplina)
            .ToListAsync();

        return View(professores);
    }

    // TELA CADASTRO
    public async Task<IActionResult> CriarProfessor()
    {
        ViewBag.Cursos = new SelectList(
            await _context.Curso.ToListAsync(),
            "Id",
            "Nome"
        );

        ViewBag.Disciplinas = await _context.Disciplina
            .Include(x => x.Curso)
            .ToListAsync();

        return View();
    }

    // CADASTRAR
    [HttpPost]
    public async Task<IActionResult> CriarProfessor(
        Professor professor,
        List<int> disciplinasSelecionadas)
    {
        await _context.Professor.AddAsync(professor);

        await _context.SaveChangesAsync();

        // salva disciplinas do professor
        foreach (var disciplinaId in disciplinasSelecionadas)
        {
            var professorDisciplina = new ProfessorDisciplina
            {
                ProfessorId = professor.Id,
                DisciplinaId = disciplinaId
            };

            await _context.ProfessorDisciplina
                .AddAsync(professorDisciplina);
        }

        await _context.SaveChangesAsync();

        TempData["Tipo"] = "success";
        TempData["Mensagem"] =
            $"Professor {professor.Nome} cadastrado com sucesso!";

        return RedirectToAction("Professores");
    }

    // TELA EDITAR
    public async Task<IActionResult> EditarProfessor(int id)
    {
        var professor = await _context.Professor
            .Include(x => x.ProfessorDisciplinas!)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (professor == null)
            return RedirectToAction("Professores");

        ViewBag.Cursos = new SelectList(
            await _context.Curso.ToListAsync(),
            "Id",
            "Nome"
        );

        ViewBag.Disciplinas = await _context.Disciplina
            .Include(x => x.Curso)
            .ToListAsync();

        return View(professor);
    }

    // EDITAR
    [HttpPost]
    public async Task<IActionResult> EditarProfessor(
        Professor professor,
        List<int> disciplinasSelecionadas)
    {
        var professorBanco = await _context.Professor
            .Include(x => x.ProfessorDisciplinas!)
            .FirstOrDefaultAsync(x => x.Id == professor.Id);

        if (professorBanco == null)
            return RedirectToAction("Professores");

        professorBanco.Nome = professor.Nome;
        professorBanco.Cpf = professor.Cpf;
        professorBanco.Siape = professor.Siape;
        professorBanco.DataNascimento = professor.DataNascimento;
        professorBanco.CursoId = professor.CursoId;

        // remove disciplinas antigas
        _context.ProfessorDisciplina.RemoveRange(
            professorBanco.ProfessorDisciplinas!);

        // adiciona novas
        foreach (var disciplinaId in disciplinasSelecionadas)
        {
            var professorDisciplina = new ProfessorDisciplina
            {
                ProfessorId = professor.Id,
                DisciplinaId = disciplinaId
            };

            await _context.ProfessorDisciplina
                .AddAsync(professorDisciplina);
        }

        await _context.SaveChangesAsync();

        TempData["Tipo"] = "success";
        TempData["Mensagem"] =
            "Professor atualizado com sucesso!";

        return RedirectToAction("Professores");
    }

    // EXCLUIR
    public async Task<IActionResult> ExcluirProfessor(int id)
    {
        var professor = await _context.Professor.FindAsync(id);

        if (professor != null)
        {
            _context.Professor.Remove(professor);

            await _context.SaveChangesAsync();

            TempData["Tipo"] = "success";
            TempData["Mensagem"] =
                "Professor excluído com sucesso!";
        }

        return RedirectToAction("Professores");
    }
}