using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using trabajo_Final_turnero.Models;

namespace trabajo_Final_turnero.Data.Configuraciones;

// Configuración de la entidad Turno separada del DbContext,
// así el módulo de Turnos no mezcla su código con el resto.
public class TurnoConfiguracion : IEntityTypeConfiguration<Turno>
{
    public void Configure(EntityTypeBuilder<Turno> entity)
    {
        entity.Ignore(t => t.FechaHoraFin);

        entity.Property(t => t.Motivo).HasMaxLength(200);

        // El estado se guarda como texto ("Reservado", "Cancelado"...) para que la tabla sea legible.
        entity.Property(t => t.Estado)
              .HasConversion<string>()
              .HasMaxLength(20);

        // Restrict: no se puede borrar un médico o paciente que tenga turnos.
        // Evita perder historial de turnos por un borrado en cascada.
        entity.HasOne(t => t.Medico)
              .WithMany()
              .HasForeignKey(t => t.MedicoId)
              .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(t => t.Paciente)
              .WithMany()
              .HasForeignKey(t => t.PacienteId)
              .OnDelete(DeleteBehavior.Restrict);

        // Índices para las búsquedas de agenda (por médico/paciente y fecha).
        entity.HasIndex(t => new { t.MedicoId, t.FechaHora });
        entity.HasIndex(t => new { t.PacienteId, t.FechaHora });
    }
}
