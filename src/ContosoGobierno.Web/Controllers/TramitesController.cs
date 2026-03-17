using Microsoft.AspNetCore.Mvc;
using ContosoGobierno.Web.Models;

namespace ContosoGobierno.Web.Controllers;

/// <summary>
/// API REST para consultar trámites de Contoso Gobierno.
/// Retorna datos en formato JSON para consumo programático.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class TramitesController : ControllerBase
{
    private readonly TramiteService _tramiteService;

    public TramitesController(TramiteService tramiteService)
    {
        _tramiteService = tramiteService;
    }

    /// <summary>
    /// Obtiene todos los trámites disponibles.
    /// GET /api/tramites
    /// </summary>
    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_tramiteService.GetAll());
    }

    /// <summary>
    /// Obtiene un trámite por su ID.
    /// GET /api/tramites/{id}
    /// </summary>
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var tramite = _tramiteService.GetById(id);
        if (tramite is null)
            return NotFound(new { error = "Trámite no encontrado", id });

        return Ok(tramite);
    }
}
