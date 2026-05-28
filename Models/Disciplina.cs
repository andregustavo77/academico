namespace Academico.Models;

public class Disciplina
{
    public int Id { get; set; }

    public string Nome { get; set; }

    public int CargaHoraria { get; set; }

    public string Periodo { get; set; }

    // CURSO
    public int? CursoId { get; set; }

    public Curso? Curso { get; set; }

    // RELAÇÃO COM ALUNOS
    public List<AlunoDisciplina>? AlunoDisciplinas { get; set; }

    // RELAÇÃO COM PROFESSORES
    public List<ProfessorDisciplina>? ProfessorDisciplinas { get; set; }
}