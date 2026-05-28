using System.ComponentModel.DataAnnotations.Schema;

namespace Academico.Models;

public class Professor : Pessoa
{
    public string Siape { get; set; } = string.Empty;

    // CURSO
    public int CursoId { get; set; }

    [ForeignKey("CursoId")]
    public Curso? Curso { get; set; }

    // DISCIPLINAS
    public List<ProfessorDisciplina>? ProfessorDisciplinas { get; set; }
}