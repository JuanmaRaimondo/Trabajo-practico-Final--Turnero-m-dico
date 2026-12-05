using AutoMapper;
using trabajo_Final_turnero.Dtos;
using trabajo_Final_turnero.Models;

namespace trabajo_Final_turnero;

public class MapperConfig
{
    public static MapperConfiguration RegisterMaps()
    {
        var mappingConfig = new MapperConfiguration(config =>
        {
            config.CreateMap<Medico, MedicoDto>();
            config.CreateMap<Paciente, PacienteDto>();
            //config.CreateMap<Turno, TurnoDto>;
        });
        return mappingConfig;
    }
}