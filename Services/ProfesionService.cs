using Microsoft.EntityFrameworkCore;
using nov.Data;
using nov.DTOs;
using nov.Models;

namespace nov.Services;

public class ProfesionService : IProfesionService
{
    private readonly AppDbContext _context;

    public ProfesionService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<ProfesionDTO>> GetAllProfesionesAsync()
    {
        var profesiones = await _context.Profesiones
            .Include(p => p.PersonaProfesiones)
                .ThenInclude(pp => pp.Persona)
            .ToListAsync();

        return profesiones.Select(p => MapToProfesionDTO(p)).ToList();
    }

    public async Task<ProfesionDTO?> GetProfesionByIdAsync(int id)
    {
        var profesion = await _context.Profesiones
            .Include(p => p.PersonaProfesiones)
                .ThenInclude(pp => pp.Persona)
            .FirstOrDefaultAsync(p => p.IdProfesion == id);

        if (profesion == null) return null;

        return MapToProfesionDTO(profesion);
    }

    public async Task<List<PersonaConFechaDTO>> GetPersonasByProfesionAsync(int profesionId)
    {
        var personasProfesiones = await _context.PersonaProfesiones
            .Where(pp => pp.ProfesionId == profesionId)
            .Include(pp => pp.Persona)
            .ToListAsync();

        return personasProfesiones.Select(pp => new PersonaConFechaDTO
        {
            IdPersona = pp.Persona.IdPersona,
            Nombre = pp.Persona.Nombre,
            Edad = pp.Persona.Edad,
            FechaInicio = pp.FechaInicio
        }).ToList();
    }

    private ProfesionDTO MapToProfesionDTO(Profesion profesion)
    {
        return new ProfesionDTO
        {
            IdProfesion = profesion.IdProfesion,
            NombreProfesion = profesion.NombreProfesion,
            AreaProfesion = profesion.AreaProfesion,
            Personas = profesion.PersonaProfesiones.Select(pp => new PersonaConFechaDTO
            {
                IdPersona = pp.Persona.IdPersona,
                Nombre = pp.Persona.Nombre,
                Edad = pp.Persona.Edad,
                FechaInicio = pp.FechaInicio
            }).ToList()
        };
    }
}