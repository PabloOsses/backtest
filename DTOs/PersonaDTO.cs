namespace nov.DTOs;

public class PersonaDTO
{
    public int IdPersona { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int? Edad { get; set; }
    public List<ProfesionConFechaDTO> Profesiones { get; set; } = new();
}

public class PersonaSimpleDTO
{
    public int IdPersona { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int? Edad { get; set; }
}

public class ProfesionConFechaDTO
{
    public int IdProfesion { get; set; }
    public string NombreProfesion { get; set; } = string.Empty;
    public string? AreaProfesion { get; set; }
    public DateTime? FechaInicio { get; set; }
}
public class CrearPersonaDTO
{
    public string Nombre { get; set; } = string.Empty;
    public int? Edad { get; set; }
    public List<int> ProfesionesIds { get; set; } = new();
}