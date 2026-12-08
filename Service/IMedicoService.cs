using trabajo_Final_turnero.Dtos;

public interface IMedicoService
{
    Task<IEnumerable<MedicoDto>> GetMedicos();
    Task<MedicoDto?> ObtenerMedico(int id);
    Task<MedicoDto?> CrearMedico(MedicoDto medicoDto);
    Task<bool> UpdateMedico(int id, MedicoDto medicoDto);
    Task<bool>BorrarMedico(int id);
}