using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using trabajo_Final_turnero.Dtos;
using trabajo_Final_turnero.Models;
using trabajo_Final_turnero.Service;

namespace trabajo_Final_turnero.Controllers;

// El controlador solo coordina: recibe la request, llama al servicio y elige la vista.
// No accede al DbContext ni tiene reglas de negocio.
public class TurnosController : Controller
{
    private readonly ITurnoService _turnoService;

    public TurnosController(ITurnoService turnoService)
    {
        _turnoService = turnoService;
    }

    // GET: /Turnos?medicoId=1&pacienteId=2&fecha=2026-12-15
    public async Task<IActionResult> Index(int? medicoId, int? pacienteId, DateTime? fecha)
    {
        var turnos = await _turnoService.BuscarAsync(medicoId, pacienteId, fecha);
        await CargarListasAsync(medicoId, pacienteId);
        ViewBag.Fecha = fecha?.ToString("yyyy-MM-dd");
        return View(turnos);
    }

    public async Task<IActionResult> Detalle(int id)
    {
        var turno = await _turnoService.ObtenerPorIdAsync(id);
        if (turno == null) return NotFound();
        return View(turno);
    }

    [HttpGet]
    public async Task<IActionResult> Crear()
    {
        await CargarListasAsync(null, null);
        var dto = new TurnoCrearDto
        {
            FechaHora = DateTime.Today.AddDays(1).AddHours(9),
            DuracionMinutos = 30
        };
        return View(dto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(TurnoCrearDto dto)
    {
        if (!ModelState.IsValid)
        {
            await CargarListasAsync(dto.MedicoId, dto.PacienteId);
            return View(dto);
        }

        try
        {
            var id = await _turnoService.CrearAsync(dto);
            TempData["Exito"] = "Turno reservado correctamente.";
            return RedirectToAction(nameof(Detalle), new { id });
        }
        catch (ReglaNegocioException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await CargarListasAsync(dto.MedicoId, dto.PacienteId);
            return View(dto);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Editar(int id)
    {
        var detalle = await _turnoService.ObtenerPorIdAsync(id);
        if (detalle == null) return NotFound();

        if (detalle.Estado != EstadoTurno.Reservado)
        {
            TempData["Error"] = $"Solo se pueden modificar turnos reservados. Este turno está {detalle.Estado}.";
            return RedirectToAction(nameof(Detalle), new { id });
        }

        var dto = await _turnoService.ObtenerParaEditarAsync(id);
        await CargarListasAsync(dto!.MedicoId, dto.PacienteId);
        return View(dto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(int id, TurnoEditarDto dto)
    {
        if (id != dto.Id) return BadRequest();

        if (!ModelState.IsValid)
        {
            await CargarListasAsync(dto.MedicoId, dto.PacienteId);
            return View(dto);
        }

        try
        {
            await _turnoService.ActualizarAsync(dto);
            TempData["Exito"] = "Turno actualizado correctamente.";
            return RedirectToAction(nameof(Detalle), new { id });
        }
        catch (ReglaNegocioException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await CargarListasAsync(dto.MedicoId, dto.PacienteId);
            return View(dto);
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarEstado(int id, EstadoTurno estado)
    {
        try
        {
            await _turnoService.CambiarEstadoAsync(id, estado);
            TempData["Exito"] = $"El turno ahora está {estado}.";
        }
        catch (ReglaNegocioException ex)
        {
            TempData["Error"] = ex.Message;
        }
        return RedirectToAction(nameof(Detalle), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Eliminar(int id)
    {
        var turno = await _turnoService.ObtenerPorIdAsync(id);
        if (turno == null) return NotFound();
        return View(turno);
    }

    [HttpPost, ActionName("Eliminar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EliminarConfirmado(int id)
    {
        try
        {
            await _turnoService.EliminarAsync(id);
            TempData["Exito"] = "Turno eliminado.";
            return RedirectToAction(nameof(Index));
        }
        catch (ReglaNegocioException ex)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(Detalle), new { id });
        }
    }

    private async Task CargarListasAsync(int? medicoId, int? pacienteId)
    {
        var medicos = await _turnoService.ObtenerMedicosAsync();
        var pacientes = await _turnoService.ObtenerPacientesAsync();

        ViewBag.Medicos = new SelectList(
            medicos.Select(m => new { m.Id, Texto = $"{m.Apellido}, {m.Nombre} ({m.Especialidad})" }),
            "Id", "Texto", medicoId);

        ViewBag.Pacientes = new SelectList(
            pacientes.Select(p => new { p.Id, Texto = $"{p.Apellido}, {p.Nombre}" }),
            "Id", "Texto", pacienteId);
    }
}
