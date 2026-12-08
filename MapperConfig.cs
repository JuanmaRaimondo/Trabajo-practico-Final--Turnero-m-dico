using AutoMapper;
using Microsoft.Extensions.Logging;
using trabajo_Final_turnero.Dtos;
using trabajo_Final_turnero.Models;
using trabajo_Final_turnero.Mappers;

namespace trabajo_Final_turnero;

public class MapperConfig
{
    public static MapperConfiguration RegisterMaps(ILoggerFactory loggerFactory)
    {
        var mappingConfig = new MapperConfiguration(config =>
        {
            config.CreateMap<Medico, MedicoDto>().ReverseMap();
            config.CreateMap<Paciente, PacienteDto>().ReverseMap();
            config.AddProfile<TurnoMapperProfile>();
        }, loggerFactory);
        return mappingConfig;
    }
}