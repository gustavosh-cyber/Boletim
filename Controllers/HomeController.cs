using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Boletim.Models;

namespace Boletim.Controllers;

public class HomeController : Controller
{
    public IActionResult Boletim()
    {
        List<string> disciplinas = new List<string> {"Matematica", "Português", "Historia", "Ciência", "Geografia"};
        List<double> notas = new List<double> {9.5, 7.0, 5.5, 4.5, 8.0};

        ViewBag.Disciplinas = disciplinas;
        ViewBag.Notas = notas;
        
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
