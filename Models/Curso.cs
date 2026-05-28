namespace Academico.Models;

public class Curso
{
    public int Id { get; set; }

    public string Nome { get; set; } = string.Empty;

    // relacionamento
    public List<Disciplina>? Disciplinas { get; set; }
}