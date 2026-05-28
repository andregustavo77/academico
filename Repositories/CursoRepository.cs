using Academico.Models;
using Microsoft.EntityFrameworkCore;

namespace Academico.Repositories;

public class CursoRepository : ICursoRepository
{
    readonly AcademicoContext _context;

    public CursoRepository(AcademicoContext context)
    {
        _context = context;
    }

    public async Task<bool> CriarCursoAsync(Curso curso)
    {
        await _context.AddAsync(curso);

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<List<Curso>> GetAllCursosAsync()
    {
        return await _context.Curso
            .Include(x => x.Disciplinas)
            .ToListAsync();
    }

    public async Task<bool> ExcluirCursoAsync(int id)
    {
        await _context.Curso
            .Where(x => x.Id == id)
            .ExecuteDeleteAsync();

        await _context.SaveChangesAsync();

        return true;
    }
}

public interface ICursoRepository
{
    Task<bool> CriarCursoAsync(Curso curso);

    Task<List<Curso>> GetAllCursosAsync();

    Task<bool> ExcluirCursoAsync(int id);
}