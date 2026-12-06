using AutoMapper;
using trabajo_Final_turnero.Dtos;
using trabajo_Final_turnero.Models;

namespace trabajo_Final_turnero.Mappers;

// Mapeos del módulo de Turnos. Se registra con una línea en MapperConfig (AddProfile).
public class TurnoMapperProfile : Profile
{
    public TurnoMapperProfile()
    {
        CreateMap<TurnoCrearDto, Turno>();
        CreateMap<TurnoEditarDto, Turno>();
        CreateMap<Turno, TurnoEditarDto>();
        CreateMap<Turno, TurnoDetalleDto>()
            .ForMember(d => d.MedicoNombreCompleto,
                o => o.MapFrom(s => s.Medico == null ? "" : s.Medico.Apellido + ", " + s.Medico.Nombre))
            .ForMember(d => d.Especialidad,
                o => o.MapFrom(s => s.Medico == null ? null : s.Medico.Especialidad))
            .ForMember(d => d.PacienteNombreCompleto,
                o => o.MapFrom(s => s.Paciente == null ? "" : s.Paciente.Apellido + ", " + s.Paciente.Nombre))
            .ForMember(d => d.Obrasocial,
                o => o.MapFrom(s => s.Paciente == null ? null : s.Paciente.Obrasocial));
    }
}
