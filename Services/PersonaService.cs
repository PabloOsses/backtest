using Microsoft.EntityFrameworkCore;
using nov.Data;
using nov.DTOs;
using nov.Models;

namespace nov.Services;

public class PersonaService : IPersonaService
{
    private readonly AppDbContext _context;

    public PersonaService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<PersonaDTO>> GetAllPersonasAsync()
    {
        var personas = await _context.Personas
            .Include(p => p.PersonaProfesiones)
                .ThenInclude(pp => pp.Profesion)
            .ToListAsync();

        return personas.Select(p => MapToPersonaDTO(p)).ToList();
    }

    public async Task<PersonaDTO?> GetPersonaByIdAsync(int id)
    {
        var persona = await _context.Personas
            .Include(p => p.PersonaProfesiones)
                .ThenInclude(pp => pp.Profesion)
            .FirstOrDefaultAsync(p => p.IdPersona == id);

        if (persona == null) return null;

        return MapToPersonaDTO(persona);
    }

    public async Task<PersonaDTO> CreatePersonaAsync(CrearPersonaDTO personaDTO)
    {
        var persona = new Persona
        {
            Nombre = personaDTO.Nombre,
            Edad = personaDTO.Edad
        };

        _context.Personas.Add(persona);
        await _context.SaveChangesAsync();

        // Agregar profesiones si se especificaron
        if (personaDTO.ProfesionesIds.Any())
        {
            foreach (var profesionId in personaDTO.ProfesionesIds)
            {
                var personaProfesion = new PersonaProfesion
                {
                    PersonaId = persona.IdPersona,
                    ProfesionId = profesionId,
                    FechaInicio = DateTime.Now
                };
                _context.PersonaProfesiones.Add(personaProfesion);
            }
            await _context.SaveChangesAsync();
        }

        return await GetPersonaByIdAsync(persona.IdPersona) ?? new PersonaDTO();
    }

    public async Task<bool> AddProfesionToPersonaAsync(int personaId, int profesionId, DateTime? fechaInicio = null)
    {
        // Verificar si ya existe la relación
        var existe = await _context.PersonaProfesiones
            .AnyAsync(pp => pp.PersonaId == personaId && pp.ProfesionId == profesionId);

        if (existe) return false;

        var personaProfesion = new PersonaProfesion
        {
            PersonaId = personaId,
            ProfesionId = profesionId,
            FechaInicio = fechaInicio ?? DateTime.Now
        };

        _context.PersonaProfesiones.Add(personaProfesion);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RemoveProfesionFromPersonaAsync(int personaId, int profesionId)
    {
        var personaProfesion = await _context.PersonaProfesiones
            .FirstOrDefaultAsync(pp => pp.PersonaId == personaId && pp.ProfesionId == profesionId);

        if (personaProfesion == null) return false;

        _context.PersonaProfesiones.Remove(personaProfesion);
        await _context.SaveChangesAsync();
        return true;
    }

    private PersonaDTO MapToPersonaDTO(Persona persona)
    {
        return new PersonaDTO
        {
            IdPersona = persona.IdPersona,
            Nombre = persona.Nombre,
            Edad = persona.Edad,
            Profesiones = persona.PersonaProfesiones.Select(pp => new ProfesionConFechaDTO
            {
                IdProfesion = pp.Profesion.IdProfesion,
                NombreProfesion = pp.Profesion.NombreProfesion,
                AreaProfesion = pp.Profesion.AreaProfesion,
                FechaInicio = pp.FechaInicio
            }).ToList()
        };
    }
}