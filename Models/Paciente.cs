namespace trabajo_Final_turnero.Models;

public class Paciente
{   
    public int Id{get;set;}
    public string? Nombre{get;set;}
    public string? Apellido{get;set;}
    public string? Email{get;set;}
    public string? Obrasocial{get;set;}

    public Paciente()
    {
    }

    public Paciente(int id, string nombre, string apellido, string email, string obrasocial)
    {
        Id = id;
        Nombre = nombre;
        Apellido = apellido;
        Email = email;
        Obrasocial = obrasocial;
    }
}