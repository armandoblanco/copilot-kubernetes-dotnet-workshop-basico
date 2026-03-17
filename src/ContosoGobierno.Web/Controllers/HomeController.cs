using Microsoft.AspNetCore.Mvc;
using ContosoGobierno.Web.Models;

namespace ContosoGobierno.Web.Controllers;

/// <summary>
/// Controlador principal que sirve la página de inicio con el catálogo de trámites.
/// </summary>
public class HomeController : Controller
{
    private readonly TramiteService _tramiteService;

    public HomeController(TramiteService tramiteService)
    {
        _tramiteService = tramiteService;
    }

    /// <summary>
    /// Página principal - muestra el catálogo de trámites de Contoso Gobierno.
    /// </summary>
    public IActionResult Index()
    {
        var tramites = _tramiteService.GetAll();
        return View(tramites);
    }
}
