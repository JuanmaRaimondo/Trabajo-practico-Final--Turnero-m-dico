using System.ComponentModel.DataAnnotations;

namespace trabajo_Final_turnero.Models;

public class Paciente
{   
    public int Id{get;set;}
    [Required]
    [MaxLength(100)]
    public string Nombre{get;set;} = string.Empty;
    [Required]
    [MaxLength(100)]
    public string Apellido{get;set;} = string.Empty;
    [MaxLength(254)]
    public string? Email{get;set;}
    [MaxLength(100)]
    public string? Obrasocial{get;set;}

    public Paciente()
    {
    }

    public Paciente(int id, string nombre, string apellido, string? email, string? obrasocial)
    {
        Id = id;
        Nombre = nombre;
        Apellido = apellido;
        Email = email;
        Obrasocial = obrasocial;
    }
}