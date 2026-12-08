using trabajo_Final_turnero.Dtos;

namespace trabajo_Final_turnero.Models;

// Datos que muestra la página de inicio (tablero).
public class InicioViewModel
{
    public int TurnosDeHoy { get; set; }
    public int TurnosPendientes { get; set; }
    public int CantidadMedicos { get; set; }
    public int CantidadPacientes { get; set; }
    public List<TurnoDetalleDto> ProximosTurnos { get; set; } = new();
}
