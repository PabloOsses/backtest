using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace nov.Models
{
public class Profesion
{
    public int IdProfesion { get; set; }
    public string NombreProfesion { get; set; } = string.Empty;
    public string? AreaProfesion { get; set; }
    
    // Relación muchos-a-muchos
    public ICollection<PersonaProfesion> PersonaProfesiones { get; set; } = new List<PersonaProfesion>();
}
}