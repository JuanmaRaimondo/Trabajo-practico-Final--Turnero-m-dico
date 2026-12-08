using Microsoft.EntityFrameworkCore;
using trabajo_Final_turnero.Data;
using trabajo_Final_turnero.Models;

public class Medicorepositorio : IMedicorepositorio
{
    private readonly ApplicationDbContext _context;

    public Medicorepositorio(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Medico>> Getmedicos()
    {
        return await _context.Medicos.AsNoTracking()
            .OrderBy(m => m.Apellido).ThenBy(m => m.Nombre)
            .ToListAsync();
    }

    public async Task Addmedico(Medico medico)
    {
        await _context.Medicos.AddAsync(medico);
        await _context.SaveChangesAsync();
    }

    public async Task Deletemedico(Medico medico)
    {
        _context.Medicos.Remove(medico);
        await _context.SaveChangesAsync();
    }

    public async Task<Medico?> Getmedico(int id)
    {
        return await _context.Medicos.FindAsync(id).AsTask();
    }

    public async Task Updatemedico(Medico medico)
    {
        _context.Entry(medico).State=EntityState.Modified;
        await _context.SaveChangesAsync();
    }
}