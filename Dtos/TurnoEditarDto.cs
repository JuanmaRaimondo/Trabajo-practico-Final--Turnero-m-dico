using System.ComponentModel.DataAnnotations;

namespace trabajo_Final_turnero.Dtos;

// Se usa para reprogramar o corregir un turno Reservado.
// No incluye Estado: el estado solo cambia por CambiarEstado (cancelar, atender...).
public class TurnoEditarDto
{
    public int Id { get; set; }

    [Display(Name = "Médico")]
    [Range(1, int.MaxValue, ErrorMessage = "Seleccioná un médico.")]
    public int MedicoId { get; set; }

    [Display(Name = "Paciente")]
    [Range(1, int.MaxValue, ErrorMessage = "Seleccioná un paciente.")]
    public int PacienteId { get; set; }

    [Display(Name = "Fecha y hora")]
    [Required(ErrorMessage = "La fecha y hora es obligatoria.")]
    public DateTime FechaHora { get; set; }

    [Display(Name = "Duración (minutos)")]
    [Range(15, 120, ErrorMessage = "La duración debe estar entre 15 y 120 minutos.")]
    public int DuracionMinutos { get; set; } = 30;

    [StringLength(200, ErrorMessage = "El motivo no puede superar los 200 caracteres.")]
    public string? Motivo { get; set; }
}
