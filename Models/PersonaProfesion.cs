using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace nov.Models
{
public class PersonaProfesion
{
    public int PersonaId { get; set; }
    public Persona Persona { get; set; } = null!;
    
    public int ProfesionId { get; set; }
    public Profesion Profesion { get; set; } = null!;
    
    public DateTime? FechaInicio { get; set; }
}
}