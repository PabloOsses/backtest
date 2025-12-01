using nov.DTOs;

namespace nov.Services;

public interface IPersonaService
{
    Task<List<PersonaDTO>> GetAllPersonasAsync();
    Task<PersonaDTO?> GetPersonaByIdAsync(int id);
    Task<PersonaDTO> CreatePersonaAsync(CrearPersonaDTO persona);
    Task<bool> AddProfesionToPersonaAsync(int personaId, int profesionId, DateTime? fechaInicio = null);
    Task<bool> RemoveProfesionFromPersonaAsync(int personaId, int profesionId);
}


