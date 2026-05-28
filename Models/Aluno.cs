using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Text;

namespace Academico.Models;

public class Aluno
{
    public int Id { get; set; }

    public string Matricula { get; set; } = string.Empty;

    public string Curso { get; set; } = string.Empty;

    public string Nome { get; set; } = string.Empty;

    public string Cpf { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    public DateTime DataNascimento { get; set; }

    public string Senha { get; set; } = string.Empty;

    // RELACIONAMENTO
    public List<AlunoDisciplina> AlunoDisciplinas { get; set; }
        = new();

    // HASH MD5
    public static string GerarHashMD5(string texto)
    {
        using var md5 = MD5.Create();

        byte[] bytes = Encoding.UTF8.GetBytes(texto);

        byte[] hash = md5.ComputeHash(bytes);

        StringBuilder sb = new StringBuilder();

        foreach (byte b in hash)
        {
            sb.Append(b.ToString("x2"));
        }

        return sb.ToString();
    }
}