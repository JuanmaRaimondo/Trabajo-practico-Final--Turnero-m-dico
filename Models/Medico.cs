namespace trabajo_Final_turnero.Models;

public class Medico
{
    public int Id{get;set;}
    public string? Nombre{get;set;}
    public string? Apellido{get;set;}
    public string? Especialidad{get;set;}

    public Medico(){}
    public Medico(int id, string nombre, string apellido, string especialidad)
    {
        Id = id;
        Nombre = nombre;
        Apellido = apellido;
        Especialidad = especialidad;
    }
}