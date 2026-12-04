using Microsoft.EntityFrameworkCore;
using trabajo_Final_turnero.Models;

namespace trabajo_Final_turnero.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options){}

    public DbSet<Medico> Medicos {get; set;}
    public DbSet<Paciente> Pacientes {get; set;}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        //Aca hay que poner el codigo cuando se haga la entidad turno.

    } 
}