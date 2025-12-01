using Microsoft.AspNetCore.Mvc;
using nov.DTOs;
using nov.Services;

namespace nov.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProfesionesController : ControllerBase
{
    private readonly IProfesionService _profesionService;

    public ProfesionesController(IProfesionService profesionService)
    {
        _profesionService = profesionService;
    }

    [HttpGet]
    public async Task<ActionResult<List<ProfesionDTO>>> GetProfesiones()
    {
        var profesiones = await _profesionService.GetAllProfesionesAsync();
        return Ok(profesiones);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProfesionDTO>> GetProfesion(int id)
    {
        var profesion = await _profesionService.GetProfesionByIdAsync(id);
        if (profesion == null) return NotFound();
        return Ok(profesion);
    }

    [HttpGet("{id}/personas")]
    public async Task<ActionResult<List<PersonaConFechaDTO>>> GetPersonasByProfesion(int id)
    {
        var personas = await _profesionService.GetPersonasByProfesionAsync(id);
        return Ok(personas);
    }
}