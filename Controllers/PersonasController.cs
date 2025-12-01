using Microsoft.AspNetCore.Mvc;
using nov.DTOs;
using nov.Services;

namespace YourProject.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PersonasController : ControllerBase
{
    private readonly IPersonaService _personaService;

    public PersonasController(IPersonaService personaService)
    {
        _personaService = personaService;
    }

    [HttpGet]
    public async Task<ActionResult<List<PersonaDTO>>> GetPersonas()
    {
        var personas = await _personaService.GetAllPersonasAsync();
        return Ok(personas);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PersonaDTO>> GetPersona(int id)
    {
        var persona = await _personaService.GetPersonaByIdAsync(id);
        if (persona == null) return NotFound();
        return Ok(persona);
    }

    [HttpPost]
    public async Task<ActionResult<PersonaDTO>> CreatePersona(CrearPersonaDTO persona)
    {
        var nuevaPersona = await _personaService.CreatePersonaAsync(persona);
        return CreatedAtAction(nameof(GetPersona), new { id = nuevaPersona.IdPersona }, nuevaPersona);
    }

    [HttpPost("{personaId}/profesiones/{profesionId}")]
    public async Task<ActionResult> AddProfesionToPersona(int personaId, int profesionId)
    {
        var resultado = await _personaService.AddProfesionToPersonaAsync(personaId, profesionId);
        if (!resultado) return BadRequest("La relación ya existe o los IDs no son válidos");
        return Ok("Profesión agregada a la persona");
    }

    [HttpDelete("{personaId}/profesiones/{profesionId}")]
    public async Task<ActionResult> RemoveProfesionFromPersona(int personaId, int profesionId)
    {
        var resultado = await _personaService.RemoveProfesionFromPersonaAsync(personaId, profesionId);
        if (!resultado) return NotFound();
        return NoContent();
    }
}