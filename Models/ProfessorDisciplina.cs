namespace Academico.Models;

public class ProfessorDisciplina
{
    public int ProfessorId { get; set; }

    public Professor? Professor { get; set; }

    public int DisciplinaId { get; set; }

    public Disciplina? Disciplina { get; set; }
}