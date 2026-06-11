using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace IMCApp.Controllers;

public class CatalogoProdutoController : Controller
{
    public IActionResult Boletim()
    {
        var produtos = new List<string>
        {
            "Teclado",
            "Mouse",
            "Monitor",
            "Notebook",
            "Impressora"
        };

        var notas = new List<double>
        {
            9.5,
            7.2,
            4.8,
            6.0,
            8.0
        };

        ViewBag.Produtos = produtos;
        ViewBag.Notas = notas;

        return View();
    }
}
