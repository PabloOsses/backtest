using nov.DTOs;

namespace nov.Services;

public interface IProfesionService
{
    Task<List<ProfesionDTO>> GetAllProfesionesAsync();
    Task<ProfesionDTO?> GetProfesionByIdAsync(int id);
    Task<List<PersonaConFechaDTO>> GetPersonasByProfesionAsync(int profesionId);
}