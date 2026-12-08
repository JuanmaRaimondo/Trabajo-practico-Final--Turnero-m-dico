using AutoMapper;
using trabajo_Final_turnero.Dtos;
using trabajo_Final_turnero.Models;

public class PacienteService : IPacienteService
{
    private readonly IPacienterepositorio _pacienteRepositorio;
    private readonly IMapper _mapper;

    public PacienteService(IPacienterepositorio pacienteRepositorio, IMapper mapper)
    {
        _pacienteRepositorio = pacienteRepositorio;
        _mapper = mapper;
    }

    public async Task<IEnumerable<PacienteDto>> GetPacientes()
    {
        var pacientes = await _pacienteRepositorio.Getpacientes();
        return _mapper.Map<IEnumerable<PacienteDto>>(pacientes);
    }

    public async Task<PacienteDto?> ObtenerPaciente(int id)
    {
        var paciente = await _pacienteRepositorio.Getpaciente(id);
        return paciente is null ? null : _mapper.Map<PacienteDto>(paciente);
    }

    public async Task<PacienteDto?> CrearPaciente(PacienteDto pacienteDto)
    {
        var paciente = _mapper.Map<Paciente>(pacienteDto);
        await _pacienteRepositorio.AddPaciente(paciente);
        return _mapper.Map<PacienteDto>(paciente);
    }

    public async Task<bool> UpdatePaciente(int id, PacienteDto pacienteDto)
    {
        if (id != pacienteDto.Id)
            return false;

        var paciente = await _pacienteRepositorio.Getpaciente(id);
        if (paciente is null)
            return false;

        _mapper.Map(pacienteDto, paciente);
        await _pacienteRepositorio.UpdatePaciente(paciente);
        return true;
    }

    public async Task<bool> BorrarPaciente(int id)
    {
        var paciente = await _pacienteRepositorio.Getpaciente(id);
        if (paciente is null)
            return false;

        await _pacienteRepositorio.DeletePaciente(paciente);
        return true;
    }
}
