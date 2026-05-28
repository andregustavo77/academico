using Academico.Models;
using Academico.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Academico.Controllers;

public class AlunoController : Controller
{
    readonly IAlunoRepository _alunoRepository;
    readonly AcademicoContext _context;

    public AlunoController(
        IAlunoRepository alunoRepository,
        AcademicoContext context)
    {
        _alunoRepository = alunoRepository;
        _context = context;
    }

    // LISTAR ALUNOS
    public async Task<IActionResult> Index()
    {
        var alunos = await _alunoRepository.GetAllAlunosAsync();

        ViewBag.Disciplinas =
            await _context.Disciplina.ToListAsync();

        return View(alunos);
    }

    // TELA CADASTRO
    public IActionResult CriarAluno()
    {
        return View();
    }

    // CADASTRAR
    [HttpPost]
    public async Task<IActionResult> CriarAlunoAsync(Aluno aluno)
    {
        if (await _alunoRepository.CriarAlunoAsync(aluno))
        {
            TempData["Tipo"] = "success";
            TempData["Mensagem"] =
                $"Aluno {aluno.Nome} cadastrado com sucesso!";
        }
        else
        {
            TempData["Tipo"] = "danger";
            TempData["Mensagem"] =
                $"Aluno {aluno.Nome} não cadastrado!";
        }

        return RedirectToAction("CriarAluno");
    }

    // TELA ATUALIZAR
    public IActionResult AtualizarAluno()
    {
        return View();
    }

    // ATUALIZAR
    [HttpPost]
    public async Task<IActionResult> AtualizarAlunoAsync(Aluno aluno)
    {
        if (await _alunoRepository.AtualizarAlunoAsync(aluno))
        {
            TempData["Tipo"] = "success";
            TempData["Mensagem"] =
                $"Aluno {aluno.Nome} atualizado com sucesso!";
        }
        else
        {
            TempData["Tipo"] = "danger";
            TempData["Mensagem"] =
                $"Aluno {aluno.Nome} não atualizado!";
        }

        return RedirectToAction("AtualizarAluno");
    }

    // EXCLUIR
    public async Task<IActionResult> ExcluirAluno(int id)
    {
        if (await _alunoRepository.ExcluirAlunoAsync(id))
        {
            TempData["Tipo"] = "success";
            TempData["Mensagem"] =
                "Aluno excluído com sucesso!";
        }
        else
        {
            TempData["Tipo"] = "danger";
            TempData["Mensagem"] =
                "Aluno não excluído!";
        }

        return RedirectToAction("Index");
    }

    // LOGIN - TELA
    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    // LOGIN - PROCESSAR
    [HttpPost]
    public async Task<IActionResult> Login(string cpf, string senha)
    {
        var aluno = await _alunoRepository.LoginAsync(cpf, senha);

        if (aluno == null)
        {
            TempData["Tipo"] = "danger";
            TempData["Mensagem"] = "CPF ou senha inválidos!";

            return RedirectToAction("Login");
        }

        TempData["Tipo"] = "success";
        TempData["Mensagem"] =
            $"Bem-vindo {aluno.Nome}!";

        return RedirectToAction("Index");
    }

    // VINCULAR DISCIPLINA
    public async Task<IActionResult> VincularDisciplina(
        int alunoId,
        int disciplinaId)
    {
        var vinculo = new AlunoDisciplina
        {
            AlunoId = alunoId,
            DisciplinaId = disciplinaId
        };

        await _context.AlunoDisciplina.AddAsync(vinculo);

        await _context.SaveChangesAsync();

        return RedirectToAction("Index");
    }
}