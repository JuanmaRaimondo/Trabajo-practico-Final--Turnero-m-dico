using AutoMapper;
using trabajo_Final_turnero.Dtos;
using trabajo_Final_turnero.Models;

public class MedicoService : IMedicoService
{
    private readonly IMedicorepositorio _medicoRepositorio;
    private readonly IMapper _mapper;

    public MedicoService(IMedicorepositorio medicoRepositorio, IMapper mapper)
    {
        _medicoRepositorio = medicoRepositorio;
        _mapper = mapper;
    }

    public async Task<IEnumerable<MedicoDto>> GetMedicos()
    {
        var medicos = await _medicoRepositorio.Getmedicos();
        return _mapper.Map<IEnumerable<MedicoDto>>(medicos);
    }

    public async Task<MedicoDto?> ObtenerMedico(int id)
    {
        var medico = await _medicoRepositorio.Getmedico(id);
        return medico is null ? null : _mapper.Map<MedicoDto>(medico);
    }

    public async Task<MedicoDto?> CrearMedico(MedicoDto medicoDto)
    {
        var medico = _mapper.Map<Medico>(medicoDto);
        await _medicoRepositorio.Addmedico(medico);
        return _mapper.Map<MedicoDto>(medico);
    }

    public async Task<bool> UpdateMedico(int id, MedicoDto medicoDto)
    {
        if (id != medicoDto.Id)
            return false;

        var medico = await _medicoRepositorio.Getmedico(id);
        if (medico is null)
            return false;

        _mapper.Map(medicoDto, medico);
        await _medicoRepositorio.Updatemedico(medico);
        return true;
    }

    public async Task<bool> BorrarMedico(int id)
    {
        var medico = await _medicoRepositorio.Getmedico(id);
        if (medico is null)
            return false;

        await _medicoRepositorio.Deletemedico(medico);
        return true;
    }
}
