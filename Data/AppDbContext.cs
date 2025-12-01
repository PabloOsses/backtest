using Microsoft.EntityFrameworkCore;
using nov.Models;

namespace nov.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Persona> Personas { get; set; }
    public DbSet<Profesion> Profesiones { get; set; }
    public DbSet<PersonaProfesion> PersonaProfesiones { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configurar Persona
        modelBuilder.Entity<Persona>().ToTable("persona");
        modelBuilder.Entity<Persona>().HasKey(p => p.IdPersona);
        modelBuilder.Entity<Persona>().Property(p => p.IdPersona).HasColumnName("id_persona");
        modelBuilder.Entity<Persona>().Property(p => p.Nombre).HasColumnName("nombre");
        modelBuilder.Entity<Persona>().Property(p => p.Edad).HasColumnName("edad");

        // Configurar Profesion
        modelBuilder.Entity<Profesion>().ToTable("profesion");
        modelBuilder.Entity<Profesion>().HasKey(p => p.IdProfesion);
        modelBuilder.Entity<Profesion>().Property(p => p.IdProfesion).HasColumnName("id_profesion");
        modelBuilder.Entity<Profesion>().Property(p => p.NombreProfesion).HasColumnName("nombre_profesion");
        modelBuilder.Entity<Profesion>().Property(p => p.AreaProfesion).HasColumnName("area_profesion");

        // Configurar tabla intermedia PersonaProfesion
        modelBuilder.Entity<PersonaProfesion>().ToTable("persona_profesion");
        modelBuilder.Entity<PersonaProfesion>().HasKey(pp => new { pp.PersonaId, pp.ProfesionId });
        
        modelBuilder.Entity<PersonaProfesion>()
            .Property(pp => pp.PersonaId)
            .HasColumnName("persona_id");
            
        modelBuilder.Entity<PersonaProfesion>()
            .Property(pp => pp.ProfesionId)
            .HasColumnName("profesion_id");
            
        modelBuilder.Entity<PersonaProfesion>()
            .Property(pp => pp.FechaInicio)
            .HasColumnName("fecha_inicio");
        
        // Relaciones
        modelBuilder.Entity<PersonaProfesion>()
            .HasOne(pp => pp.Persona)
            .WithMany(p => p.PersonaProfesiones)
            .HasForeignKey(pp => pp.PersonaId);
            
        modelBuilder.Entity<PersonaProfesion>()
            .HasOne(pp => pp.Profesion)
            .WithMany(pr => pr.PersonaProfesiones)
            .HasForeignKey(pp => pp.ProfesionId);
    }
}