using Academico.Models;
using Microsoft.EntityFrameworkCore;

namespace Academico.Repositories;

public class ProfessorRepository : IProfessorRepository
{
    readonly AcademicoContext _context;

    public ProfessorRepository(AcademicoContext context)
    {
        _context = context;
    }

    public async Task<bool> CriarProfessorAsync(Professor professor)
    {
        await _context.AddAsync(professor);

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<List<Professor>> GetAllProfessoresAsync()
    {
        return await _context.Professor.ToListAsync();
    }

    // excluir professor
    public async Task<bool> ExcluirProfessorAsync(int id)
    {
        await _context.Professor
            .Where(x => x.Id == id)
            .ExecuteDeleteAsync();

        await _context.SaveChangesAsync();

        return true;
    }
}

public interface IProfessorRepository
{
    Task<bool> CriarProfessorAsync(Professor Professor);

    Task<List<Professor>> GetAllProfessoresAsync();

    Task<bool> ExcluirProfessorAsync(int id);
}