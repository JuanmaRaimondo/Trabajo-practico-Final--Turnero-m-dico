using System.ComponentModel.DataAnnotations;

namespace trabajo_Final_turnero.Models;

public class Medico
{
    public int Id{get;set;}
    [Required]
    [MaxLength(100)]
    public string Nombre{get;set;} = string.Empty;
    [Required]
    [MaxLength(100)]
    public string Apellido{get;set;} = string.Empty;
    [MaxLength(100)]
    public string? Especialidad{get;set;}

    public Medico(){}
    public Medico(int id, string nombre, string apellido, string? especialidad)
    {
        Id = id;
        Nombre = nombre;
        Apellido = apellido;
        Especialidad = especialidad;
    }
}