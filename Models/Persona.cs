using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace nov.Models
{
public class Persona
{
    public int IdPersona { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int? Edad { get; set; }
    
    // Relación muchos-a-muchos
    public ICollection<PersonaProfesion> PersonaProfesiones { get; set; } = new List<PersonaProfesion>();
}
}