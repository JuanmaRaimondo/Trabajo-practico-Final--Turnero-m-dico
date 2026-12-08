using Microsoft.EntityFrameworkCore;
using trabajo_Final_turnero.Data;
using trabajo_Final_turnero.Models;

public class Pacienterepositorio : IPacienterepositorio
{
    private readonly ApplicationDbContext _context;

    public Pacienterepositorio(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Paciente>> Getpacientes()
    {
        return await _context.Pacientes.AsNoTracking()
            .OrderBy(p => p.Apellido).ThenBy(p => p.Nombre)
            .ToListAsync();
    }

    public async Task AddPaciente(Paciente paciente)
    {
        _context.Pacientes.Add(paciente);
        await _context.SaveChangesAsync();
    }

    public async Task DeletePaciente(Paciente paciente)
    {
        _context.Pacientes.Remove(paciente);
        await _context.SaveChangesAsync();
    }

    public async Task<Paciente?> Getpaciente(int id)
    {
        return await _context.Pacientes.FindAsync(id).AsTask();
    }

    public async Task UpdatePaciente(Paciente paciente)
    {
        _context.Entry(paciente).State=EntityState.Modified;
        await _context.SaveChangesAsync();
    }
}