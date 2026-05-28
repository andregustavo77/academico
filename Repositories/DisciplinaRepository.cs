using Academico.Models;
using Microsoft.EntityFrameworkCore;

namespace Academico.Repositories;

public class DisciplinaRepository : IDisciplinaRepository
{
    readonly AcademicoContext _context;

    public DisciplinaRepository(AcademicoContext context)
    {
        _context = context;
    }

    // criar disciplina
    public async Task<bool> CriarDisciplinaAsync(Disciplina disciplina)
    {
        await _context.AddAsync(disciplina);

        await _context.SaveChangesAsync();

        return true;
    }

    // listar disciplinas
    public async Task<List<Disciplina>> GetAllDisciplinasAsync()
    {
        return await _context.Disciplina

            // CURSO
            .Include(x => x.Curso)

            // ALUNOS
            .Include(x => x.AlunoDisciplinas)
            .ThenInclude(x => x.Aluno)

            // PROFESSORES
            .Include(x => x.ProfessorDisciplinas)
            .ThenInclude(x => x.Professor)

            .ToListAsync();
    }

    // excluir
    public async Task<bool> ExcluirDisciplinaAsync(int id)
    {
        await _context.Disciplina
            .Where(x => x.Id == id)
            .ExecuteDeleteAsync();

        await _context.SaveChangesAsync();

        return true;
    }

    // atualizar
    public async Task<bool> AtualizarDisciplinaAsync(Disciplina disciplina)
    {
        var disciplinaBanco = await _context.Disciplina
            .FirstOrDefaultAsync(x => x.Id == disciplina.Id);

        if (disciplinaBanco == null)
            return false;

        disciplinaBanco.Nome = disciplina.Nome;

        disciplinaBanco.CargaHoraria =
            disciplina.CargaHoraria;

        disciplinaBanco.Periodo =
            disciplina.Periodo;

        disciplinaBanco.CursoId =
            disciplina.CursoId;

        await _context.SaveChangesAsync();

        return true;
    }
}

public interface IDisciplinaRepository
{
    Task<bool> CriarDisciplinaAsync(
        Disciplina disciplina);

    Task<List<Disciplina>> GetAllDisciplinasAsync();

    Task<bool> ExcluirDisciplinaAsync(int id);

    Task<bool> AtualizarDisciplinaAsync(
        Disciplina disciplina);
}