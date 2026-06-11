using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using IMCApp.Models;

namespace IMCApp.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public IActionResult Boletim()
    {
        ViewBag.Disciplinas = new List<string>
        {
            "Matemática",
            "Português",
            "Ciências",
            "História",
            "Inglês"
        };

        ViewBag.Notas = new List<double>
        {
            8.5,
            7.0,
            4.8,
            9.1,
            6.3
        };

        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
