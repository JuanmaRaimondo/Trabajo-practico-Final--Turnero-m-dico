using trabajo_Final_turnero.Models;

namespace trabajo_Final_turnero.Repositorios;

public interface ITurnoRepositorio
{
    Task<List<Turno>> BuscarAsync(int? medicoId, int? pacienteId, DateTime? fecha);
    Task<Turno?> ObtenerPorIdAsync(int id);

    // Turnos no cancelados de un día (los cancelados liberan el horario).
    Task<List<Turno>> ObtenerActivosDeMedicoEnFechaAsync(int medicoId, DateTime fecha, int? excluirTurnoId = null);
    Task<List<Turno>> ObtenerActivosDePacienteEnFechaAsync(int pacienteId, DateTime fecha, int? excluirTurnoId = null);

    // Consultas que necesita la agenda sobre médicos y pacientes (solo lectura).
    Task<bool> ExisteMedicoAsync(int medicoId);
    Task<bool> ExistePacienteAsync(int pacienteId);
    Task<List<Medico>> ObtenerMedicosAsync();
    Task<List<Paciente>> ObtenerPacientesAsync();

    Task AgregarAsync(Turno turno);
    Task ActualizarAsync(Turno turno);
    Task EliminarAsync(Turno turno);
}
