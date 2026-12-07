using Microsoft.EntityFrameworkCore;
using trabajo_Final_turnero.Data;
using trabajo_Final_turnero.Models;

namespace trabajo_Final_turnero.Repositorios;

public class TurnoRepositorio : ITurnoRepositorio
{
    private readonly ApplicationDbContext _context;

    public TurnoRepositorio(ApplicationDbContext context)
    {
        _context = context;
    }

    private IQueryable<Turno> ConMedicoYPaciente()
    {
        return _context.Turnos
            .Include(t => t.Medico)
            .Include(t => t.Paciente);
    }

    public async Task<List<Turno>> BuscarAsync(int? medicoId, int? pacienteId, DateTime? fecha)
    {
        IQueryable<Turno> query = ConMedicoYPaciente().AsNoTracking();

        if (medicoId.HasValue)
            query = query.Where(t => t.MedicoId == medicoId.Value);

        if (pacienteId.HasValue)
            query = query.Where(t => t.PacienteId == pacienteId.Value);

        if (fecha.HasValue)
        {
            var desde = fecha.Value.Date;
            var hasta = desde.AddDays(1);
            query = query.Where(t => t.FechaHora >= desde && t.FechaHora < hasta);
        }

        return await query.OrderBy(t => t.FechaHora).ToListAsync();
    }

    public async Task<Turno?> ObtenerPorIdAsync(int id)
    {
        return await ConMedicoYPaciente().FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<List<Turno>> ObtenerActivosDeMedicoEnFechaAsync(int medicoId, DateTime fecha, int? excluirTurnoId = null)
    {
        var desde = fecha.Date;
        var hasta = desde.AddDays(1);

        return await _context.Turnos
            .AsNoTracking()
            .Where(t => t.MedicoId == medicoId
                     && t.Estado != EstadoTurno.Cancelado
                     && t.FechaHora >= desde && t.FechaHora < hasta
                     && (excluirTurnoId == null || t.Id != excluirTurnoId))
            .ToListAsync();
    }

    public async Task<List<Turno>> ObtenerActivosDePacienteEnFechaAsync(int pacienteId, DateTime fecha, int? excluirTurnoId = null)
    {
        var desde = fecha.Date;
        var hasta = desde.AddDays(1);

        return await _context.Turnos
            .AsNoTracking()
            .Where(t => t.PacienteId == pacienteId
                     && t.Estado != EstadoTurno.Cancelado
                     && t.FechaHora >= desde && t.FechaHora < hasta
                     && (excluirTurnoId == null || t.Id != excluirTurnoId))
            .ToListAsync();
    }

    public async Task<bool> ExisteMedicoAsync(int medicoId)
    {
        return await _context.Medicos.AnyAsync(m => m.Id == medicoId);
    }

    public async Task<bool> ExistePacienteAsync(int pacienteId)
    {
        return await _context.Pacientes.AnyAsync(p => p.Id == pacienteId);
    }

    public async Task<List<Medico>> ObtenerMedicosAsync()
    {
        return await _context.Medicos.AsNoTracking()
            .OrderBy(m => m.Apellido).ThenBy(m => m.Nombre)
            .ToListAsync();
    }

    public async Task<List<Paciente>> ObtenerPacientesAsync()
    {
        return await _context.Pacientes.AsNoTracking()
            .OrderBy(p => p.Apellido).ThenBy(p => p.Nombre)
            .ToListAsync();
    }

    public async Task AgregarAsync(Turno turno)
    {
        _context.Turnos.Add(turno);
        await _context.SaveChangesAsync();
    }

    public async Task ActualizarAsync(Turno turno)
    {
        _context.Turnos.Update(turno);
        await _context.SaveChangesAsync();
    }

    public async Task EliminarAsync(Turno turno)
    {
        _context.Turnos.Remove(turno);
        await _context.SaveChangesAsync();
    }
}
