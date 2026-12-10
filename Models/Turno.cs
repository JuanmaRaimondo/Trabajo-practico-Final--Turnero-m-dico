using System.ComponentModel.DataAnnotations;

namespace trabajo_Final_turnero.Models;

public class Turno
{
    public int Id { get; set; }

    public int MedicoId { get; set; }
    public Medico? Medico { get; set; }

    public int PacienteId { get; set; }
    public Paciente? Paciente { get; set; }

    public DateTime FechaHora { get; set; }
    public int DuracionMinutos { get; set; } = 30;

    public EstadoTurno Estado { get; set; } = EstadoTurno.Reservado;
    [MaxLength(200)]
    public string? Motivo { get; set; }

    // Propiedad calculada: no se guarda en la base (ver Ignore en el DbContext).
    public DateTime FechaHoraFin => FechaHora.AddMinutes(DuracionMinutos);
}
