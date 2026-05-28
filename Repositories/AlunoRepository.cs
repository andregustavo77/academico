using Academico.Models;
using Microsoft.EntityFrameworkCore;

namespace Academico.Repositories;

public class AlunoRepository : IAlunoRepository
{
    readonly AcademicoContext _context;

    public AlunoRepository(AcademicoContext context)
    {
        _context = context;
    }

    // CRIAR ALUNO
    public async Task<bool> CriarAlunoAsync(Aluno aluno)
    {
        aluno.Matricula = $"{DateTime.Now.Year}{_context.Aluno.CountAsync().Result}{new Random().Next(0, 99)}";

        // HASH MD5 DA SENHA
        aluno.Senha = Aluno.GerarHashMD5(aluno.Senha);

        await _context.AddAsync(aluno);

        await _context.SaveChangesAsync();

        return true;
    }

    // LISTAR TODOS
    public async Task<List<Aluno>> GetAllAlunosAsync()
    {
        return await _context.Aluno.ToListAsync();
    }

    // ATUALIZAR
    public async Task<bool> AtualizarAlunoAsync(Aluno aluno)
    {
        var alunoBanco = await _context.Aluno
            .FirstOrDefaultAsync(x => x.Id == aluno.Id);

        if (alunoBanco == null)
            return false;

        alunoBanco.Nome = aluno.Nome;
        alunoBanco.Cpf = aluno.Cpf;
        alunoBanco.Curso = aluno.Curso;
        alunoBanco.DataNascimento = aluno.DataNascimento;

        // atualiza senha somente se digitou algo
        if (!string.IsNullOrEmpty(aluno.Senha))
        {
            alunoBanco.Senha = Aluno.GerarHashMD5(aluno.Senha);
        }

        await _context.SaveChangesAsync();

        return true;
    }

    // EXCLUIR
    public async Task<bool> ExcluirAlunoAsync(int id)
    {
        await _context.Aluno
            .Where(x => x.Id == id)
            .ExecuteDeleteAsync();

        await _context.SaveChangesAsync();

        return true;
    }

    // LOGIN
    public async Task<Aluno?> LoginAsync(string cpf, string senha)
    {
        string senhaHash = Aluno.GerarHashMD5(senha);

        return await _context.Aluno
            .FirstOrDefaultAsync(x =>
                x.Cpf == cpf &&
                x.Senha == senhaHash);
    }
}

public interface IAlunoRepository
{
    Task<bool> CriarAlunoAsync(Aluno aluno);

    Task<List<Aluno>> GetAllAlunosAsync();

    Task<bool> AtualizarAlunoAsync(Aluno aluno);

    Task<bool> ExcluirAlunoAsync(int id);

    Task<Aluno?> LoginAsync(string cpf, string senha);
}