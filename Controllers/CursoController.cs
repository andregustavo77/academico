using Academico.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Academico.Controllers;

public class CursoController : Controller
{
    readonly AcademicoContext _context;

    public CursoController(AcademicoContext context)
    {
        _context = context;
    }

    // LISTAR
    public async Task<IActionResult> Index()
    {
        return View(await _context.Curso.ToListAsync());
    }

    // TELA
    public IActionResult Criar()
    {
        return View();
    }

    // CADASTRAR
    [HttpPost]
    public async Task<IActionResult> Criar(Curso curso)
    {
        await _context.Curso.AddAsync(curso);

        await _context.SaveChangesAsync();

        return RedirectToAction("Index");
    }

    // EXCLUIR
    public async Task<IActionResult> Excluir(int id)
    {
        var curso = await _context.Curso.FindAsync(id);

        if (curso != null)
        {
            _context.Curso.Remove(curso);

            await _context.SaveChangesAsync();
        }

        return RedirectToAction("Index");
    }
}