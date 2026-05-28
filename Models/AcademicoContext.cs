using Microsoft.EntityFrameworkCore;

namespace Academico.Models;

public class AcademicoContext : DbContext
{
    public AcademicoContext(DbContextOptions options)
        : base(options)
    {
    }

    // TABELAS
    public DbSet<Professor> Professor { get; set; }

    public DbSet<Aluno> Aluno { get; set; }

    public DbSet<Disciplina> Disciplina { get; set; }

    public DbSet<Curso> Curso { get; set; }

    public DbSet<AlunoDisciplina> AlunoDisciplina { get; set; }

    public DbSet<ProfessorDisciplina> ProfessorDisciplina { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // =========================
        // ALUNO X DISCIPLINA
        // =========================

        modelBuilder.Entity<AlunoDisciplina>()
            .HasKey(x => new
            {
                x.AlunoId,
                x.DisciplinaId
            });

        modelBuilder.Entity<AlunoDisciplina>()
            .HasOne(x => x.Aluno)
            .WithMany(x => x.AlunoDisciplinas)
            .HasForeignKey(x => x.AlunoId);

        modelBuilder.Entity<AlunoDisciplina>()
            .HasOne(x => x.Disciplina)
            .WithMany(x => x.AlunoDisciplinas)
            .HasForeignKey(x => x.DisciplinaId);

        // =========================
        // PROFESSOR X DISCIPLINA
        // =========================

        modelBuilder.Entity<ProfessorDisciplina>()
            .HasKey(x => new
            {
                x.ProfessorId,
                x.DisciplinaId
            });

        modelBuilder.Entity<ProfessorDisciplina>()
            .HasOne(x => x.Professor)
            .WithMany(x => x.ProfessorDisciplinas)
            .HasForeignKey(x => x.ProfessorId);

        modelBuilder.Entity<ProfessorDisciplina>()
            .HasOne(x => x.Disciplina)
            .WithMany(x => x.ProfessorDisciplinas)
            .HasForeignKey(x => x.DisciplinaId);

        base.OnModelCreating(modelBuilder);
    }
}