using trabajo_Final_turnero.Models;

public interface IPacienterepositorio
{
    Task<List<Paciente>> Getpacientes();
    Task<Paciente?> Getpaciente(int id);
    Task AddPaciente(Paciente paciente);
    Task UpdatePaciente(Paciente paciente);
    Task DeletePaciente(Paciente paciente);
    
}