using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Academico.Controllers;

public class HomeController : Controller
{
    // página pública
    public IActionResult Site()
    {
        return View();
    }

    // sistema interno
    [Authorize]
    public IActionResult Index()
    {
        return View();
    }
}