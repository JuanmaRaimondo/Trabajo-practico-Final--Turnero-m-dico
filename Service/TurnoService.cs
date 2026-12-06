using AutoMapper;
using trabajo_Final_turnero.Dtos;
using trabajo_Final_turnero.Models;
using trabajo_Final_turnero.Repositorios;

namespace trabajo_Final_turnero.Service;

public class TurnoService : ITurnoService
{
    private const int HoraApertura = 8;
    private const int HoraCierre = 20;

    private readonly ITurnoRepositorio _turnoRepositorio;
    private readonly IMapper _mapper;

    public TurnoService(ITurnoRepositorio turnoRepositorio, IMapper mapper)
    {
        _turnoRepositorio = turnoRepositorio;
        _mapper = mapper;
    }

    public async Task<List<TurnoDetalleDto>> BuscarAsync(int? medicoId, int? pacienteId, DateTime? fecha)
    {
        var turnos = await _turnoRepositorio.BuscarAsync(medicoId, pacienteId, fecha);
        return _mapper.Map<List<TurnoDetalleDto>>(turnos);
    }

    public async Task<TurnoDetalleDto?> ObtenerPorIdAsync(int id)
    {
        var turno = await _turnoRepositorio.ObtenerPorIdAsync(id);
        return turno == null ? null : _mapper.Map<TurnoDetalleDto>(turno);
    }

    public async Task<TurnoEditarDto?> ObtenerParaEditarAsync(int id)
    {
        var turno = await _turnoRepositorio.ObtenerPorIdAsync(id);
        return turno == null ? null : _mapper.Map<TurnoEditarDto>(turno);
    }

    public async Task<int> CrearAsync(TurnoCrearDto dto)
    {
        await ValidarTurnoAsync(dto.MedicoId, dto.PacienteId, dto.FechaHora, dto.DuracionMinutos, turnoIdExcluido: null);

        var turno = _mapper.Map<Turno>(dto);
        turno.Estado = EstadoTurno.Reservado;

        await _turnoRepositorio.AgregarAsync(turno);
        return turno.Id;
    }

    public async Task ActualizarAsync(TurnoEditarDto dto)
    {
        var turno = await ObtenerExistenteAsync(dto.Id);

        if (turno.Estado != EstadoTurno.Reservado)
            throw new ReglaNegocioException($"Solo se pueden modificar turnos reservados. Este turno está {turno.Estado}.");

        // Se excluye el propio turno para que no "choque" consigo mismo al reprogramar.
        await ValidarTurnoAsync(dto.MedicoId, dto.PacienteId, dto.FechaHora, dto.DuracionMinutos, turnoIdExcluido: dto.Id);

        _mapper.Map(dto, turno);
        await _turnoRepositorio.ActualizarAsync(turno);
    }

    public async Task CambiarEstadoAsync(int id, EstadoTurno nuevoEstado)
    {
        if (!Enum.IsDefined(nuevoEstado))
            throw new ReglaNegocioException("El estado indicado no es válido.");

        var turno = await ObtenerExistenteAsync(id);

        if (turno.Estado == nuevoEstado)
            throw new ReglaNegocioException($"El turno ya está {nuevoEstado}.");

        // Atendido, Cancelado y Ausente son estados finales.
        if (turno.Estado != EstadoTurno.Reservado)
            throw new ReglaNegocioException($"Un turno {turno.Estado} ya no puede cambiar de estado.");

        if ((nuevoEstado == EstadoTurno.Atendido || nuevoEstado == EstadoTurno.Ausente)
            && turno.FechaHora > DateTime.Now)
            throw new ReglaNegocioException("No se puede marcar como atendido o ausente un turno que todavía no ocurrió.");

        turno.Estado = nuevoEstado;
        await _turnoRepositorio.ActualizarAsync(turno);
    }

    public async Task EliminarAsync(int id)
    {
        var turno = await ObtenerExistenteAsync(id);

        if (turno.Estado == EstadoTurno.Atendido)
            throw new ReglaNegocioException("Un turno atendido no se puede eliminar: forma parte del historial del paciente.");

        await _turnoRepositorio.EliminarAsync(turno);
    }

    public async Task<List<MedicoDto>> ObtenerMedicosAsync()
    {
        var medicos = await _turnoRepositorio.ObtenerMedicosAsync();
        return _mapper.Map<List<MedicoDto>>(medicos);
    }

    public async Task<List<PacienteDto>> ObtenerPacientesAsync()
    {
        var pacientes = await _turnoRepositorio.ObtenerPacientesAsync();
        return _mapper.Map<List<PacienteDto>>(pacientes);
    }

    // ---------- Reglas de negocio ----------

    private async Task<Turno> ObtenerExistenteAsync(int id)
    {
        var turno = await _turnoRepositorio.ObtenerPorIdAsync(id);
        if (turno == null)
            throw new ReglaNegocioException($"No existe un turno con Id {id}.");
        return turno;
    }

    private async Task ValidarTurnoAsync(int medicoId, int pacienteId, DateTime inicio, int duracionMinutos, int? turnoIdExcluido)
    {
        if (!await _turnoRepositorio.ExisteMedicoAsync(medicoId))
            throw new ReglaNegocioException("El médico seleccionado no existe.");

        if (!await _turnoRepositorio.ExistePacienteAsync(pacienteId))
            throw new ReglaNegocioException("El paciente seleccionado no existe.");

        if (duracionMinutos < 15 || duracionMinutos > 120)
            throw new ReglaNegocioException("La duración debe estar entre 15 y 120 minutos.");

        if (inicio <= DateTime.Now)
            throw new ReglaNegocioException("No se puede agendar un turno en una fecha u hora pasada.");

        if (inicio.DayOfWeek == DayOfWeek.Sunday)
            throw new ReglaNegocioException("Los domingos no hay atención.");

        var fin = inicio.AddMinutes(duracionMinutos);
        var apertura = inicio.Date.AddHours(HoraApertura);
        var cierre = inicio.Date.AddHours(HoraCierre);

        if (inicio < apertura || fin > cierre)
            throw new ReglaNegocioException($"El turno tiene que estar dentro del horario de atención ({HoraApertura:00}:00 a {HoraCierre:00}:00).");

        var turnosMedico = await _turnoRepositorio.ObtenerActivosDeMedicoEnFechaAsync(medicoId, inicio, turnoIdExcluido);
        var choqueMedico = turnosMedico.FirstOrDefault(t => SeSuperponen(inicio, fin, t.FechaHora, t.FechaHoraFin));
        if (choqueMedico != null)
            throw new ReglaNegocioException(
                $"El médico ya tiene un turno de {choqueMedico.FechaHora:HH:mm} a {choqueMedico.FechaHoraFin:HH:mm} ese día.");

        var turnosPaciente = await _turnoRepositorio.ObtenerActivosDePacienteEnFechaAsync(pacienteId, inicio, turnoIdExcluido);
        var choquePaciente = turnosPaciente.FirstOrDefault(t => SeSuperponen(inicio, fin, t.FechaHora, t.FechaHoraFin));
        if (choquePaciente != null)
            throw new ReglaNegocioException(
                $"El paciente ya tiene un turno de {choquePaciente.FechaHora:HH:mm} a {choquePaciente.FechaHoraFin:HH:mm} ese día.");
    }

    // Dos intervalos [inicioA, finA) y [inicioB, finB) se pisan si cada uno empieza antes de que termine el otro.
    // Un turno que termina 10:30 y otro que empieza 10:30 NO se superponen.
    private static bool SeSuperponen(DateTime inicioA, DateTime finA, DateTime inicioB, DateTime finB)
    {
        return inicioA < finB && inicioB < finA;
    }
}
