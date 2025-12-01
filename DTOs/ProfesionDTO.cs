namespace nov.DTOs;

public class ProfesionDTO
{
    public int IdProfesion { get; set; }
    public string NombreProfesion { get; set; } = string.Empty;
    public string? AreaProfesion { get; set; }
    public List<PersonaConFechaDTO> Personas { get; set; } = new();
}

public class ProfesionSimpleDTO
{
    public int IdProfesion { get; set; }
    public string NombreProfesion { get; set; } = string.Empty;
    public string? AreaProfesion { get; set; }
}

public class PersonaConFechaDTO
{
    public int IdPersona { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int? Edad { get; set; }
    public DateTime? FechaInicio { get; set; }
}