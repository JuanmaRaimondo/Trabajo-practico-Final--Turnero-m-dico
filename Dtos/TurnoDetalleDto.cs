using trabajo_Final_turnero.Models;

namespace trabajo_Final_turnero.Dtos;

// DTO de salida: datos legibles para listar y ver detalle.
public class TurnoDetalleDto
{
    public int Id { get; set; }

    public int MedicoId { get; set; }
    public string MedicoNombreCompleto { get; set; } = string.Empty;
    public string? Especialidad { get; set; }

    public int PacienteId { get; set; }
    public string PacienteNombreCompleto { get; set; } = string.Empty;
    public string? Obrasocial { get; set; }

    public DateTime FechaHora { get; set; }
    public DateTime FechaHoraFin { get; set; }
    public int DuracionMinutos { get; set; }

    public EstadoTurno Estado { get; set; }
    public string? Motivo { get; set; }
}
