using trabajo_Final_turnero.Dtos;
using trabajo_Final_turnero.Models;

namespace trabajo_Final_turnero.Service;

public interface ITurnoService
{
    Task<List<TurnoDetalleDto>> BuscarAsync(int? medicoId, int? pacienteId, DateTime? fecha);
    Task<TurnoDetalleDto?> ObtenerPorIdAsync(int id);
    Task<TurnoEditarDto?> ObtenerParaEditarAsync(int id);

    Task<int> CrearAsync(TurnoCrearDto dto);
    Task ActualizarAsync(TurnoEditarDto dto);
    Task CambiarEstadoAsync(int id, EstadoTurno nuevoEstado);
    Task EliminarAsync(int id);

    // Datos para los desplegables del formulario de turnos.
    Task<List<MedicoDto>> ObtenerMedicosAsync();
    Task<List<PacienteDto>> ObtenerPacientesAsync();
}
