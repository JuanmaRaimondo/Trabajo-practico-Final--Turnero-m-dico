namespace trabajo_Final_turnero.Service;

// Se lanza cuando una operación viola una regla del negocio (horario ocupado, fecha pasada...).
// El controlador la atrapa y muestra el mensaje al usuario sin que la app explote.
public class ReglaNegocioException : Exception
{
    public ReglaNegocioException(string mensaje) : base(mensaje) { }
}
