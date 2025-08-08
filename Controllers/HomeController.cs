using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using net.Models;

namespace net.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View(new categoria());
    }

    private static categoria newCategoria()
    {
        List<peliculas> peliculas = new List<peliculas>();
        categoria categoria = new categoria();
        categoria.peliculas = peliculas;
        return categoria;
        
    }


    public IActionResult SeleccionarCategoria(categoria categoria)
    {
        if (ModelState.IsValid)
        {
            var peliculasParaMostrar = new List<peliculas>();

            if (categoria.categoriaP == "Comedia")
            {
                peliculasParaMostrar = new List<peliculas>
                {
                    new peliculas { nombre = "Superbad", descripcion = "Dos adolescentes inadaptados...", añoE = "2007" },
                    new peliculas { nombre = "The Hangover", descripcion = "Una despedida de soltero en Las Vegas...", añoE = "2009" },
                    new peliculas { nombre = "Booksmart", descripcion = "Dos excelentes estudiantes deciden...", añoE = "2019" }
                };
            }
            else if (categoria.categoriaP == "Accion")
            {
                peliculasParaMostrar = new List<peliculas>
                {
                    new peliculas { nombre = "John Wick", descripcion = "Un ex-asesino a sueldo vuelve a la acción.", añoE = "2014" },
                    new peliculas { nombre = "Mad Max: Fury Road", descripcion = "En un páramo post-apocalíptico...", añoE = "2015" },
                    new peliculas { nombre = "Die Hard", descripcion = "Un policía de NY se enfrenta a terroristas.", añoE = "1988" }
                };
            }
            else if (categoria.categoriaP == "Drama")
            {
                peliculasParaMostrar = new List<peliculas>
                {
                    new peliculas { nombre = "The Shawshank Redemption", descripcion = "Dos hombres encarcelados...", añoE = "1994" },
                    new peliculas { nombre = "Forrest Gump", descripcion = "La vida de un hombre de buen corazón...", añoE = "1994" },
                    new peliculas { nombre = "Parasite", descripcion = "La codicia y la discriminación de clase...", añoE = "2019" }
                };
            }

            categoria.peliculas = peliculasParaMostrar;

        }
        return View("Index", categoria);
    }

    public IActionResult AñadirPelicula(deseable deseable)
    {
        if (ModelState.IsValid)
        {
            TempData["MensajeExito"] = $"La película '{deseable.nombre}' se ha añadido correctamente.";
            return RedirectToAction("Privacy");
        }
        return View("Index", new categoria()); 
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
