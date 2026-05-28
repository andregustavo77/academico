using Academico.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Academico.Controllers;

public class AuthController : Controller
{
    readonly AcademicoContext _context;

    public AuthController(AcademicoContext context)
    {
        _context = context;
    }

    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(string cpf, string senha)
    {
        string senhaMd5 = GerarMd5(senha);

        var aluno = await _context.Aluno
            .FirstOrDefaultAsync(x =>
                x.Cpf == cpf &&
                x.Senha == senhaMd5);

        if (aluno == null)
        {
            TempData["Tipo"] = "danger";
            TempData["Mensagem"] = "CPF ou senha inválidos";
            return RedirectToAction("Login");
        }

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, aluno.Nome),
            new Claim(ClaimTypes.NameIdentifier, aluno.Id.ToString())
        };

        var identity = new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults.AuthenticationScheme
        );

        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal
        );

        return RedirectToAction("Index", "Home");
    }

    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme
        );

        return RedirectToAction("Site");
    }

    string GerarMd5(string texto)
    {
        using var md5 = MD5.Create();

        byte[] bytes = Encoding.UTF8.GetBytes(texto);

        byte[] hash = md5.ComputeHash(bytes);

        return Convert.ToHexString(hash);
    }
}