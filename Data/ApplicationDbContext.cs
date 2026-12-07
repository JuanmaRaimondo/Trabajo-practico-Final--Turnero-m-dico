using Microsoft.EntityFrameworkCore;
using trabajo_Final_turnero.Models;
using trabajo_Final_turnero.Data.Configuraciones;

namespace trabajo_Final_turnero.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options){}

    public DbSet<Medico> Medicos {get; set;}
    public DbSet<Paciente> Pacientes {get; set;}
    public DbSet<Turno> Turnos {get; set;}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfiguration(new TurnoConfiguracion());

    } 
}