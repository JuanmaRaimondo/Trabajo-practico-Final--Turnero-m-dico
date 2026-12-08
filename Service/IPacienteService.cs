using trabajo_Final_turnero.Dtos;

public interface IPacienteService
{
    Task<IEnumerable<PacienteDto>> GetPacientes();
    Task<PacienteDto?> ObtenerPaciente(int id);
    Task<PacienteDto?> CrearPaciente(PacienteDto pacienteDto);
    Task<bool> UpdatePaciente(int id, PacienteDto pacienteDto);
    Task<bool>BorrarPaciente(int id);
}