using Microsoft.AspNetCore.Mvc;
using trabajo_Final_turnero.Dtos;
using trabajo_Final_turnero.Service;

namespace trabajo_Final_turnero.Controllers;

public class PacientesController : Controller
{
    private readonly IPacienteService _pacienteService;

    public PacientesController(IPacienteService pacienteService)
    {
        _pacienteService = pacienteService;
    }

    public async Task<IActionResult> Index()
    {
        var pacientes = await _pacienteService.GetPacientes();
        return View(pacientes);
    }

    public async Task<IActionResult> Detalle(int id)
    {
        var paciente = await _pacienteService.ObtenerPaciente(id);
        if (paciente is null)
            return NotFound();

        return View(paciente);
    }

    [HttpGet]
    public IActionResult Crear()
    {
        return View(new PacienteDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(PacienteDto pacienteDto)
    {
        if (!ModelState.IsValid)
            return View(pacienteDto);

        var paciente = await _pacienteService.CrearPaciente(pacienteDto);
        if (paciente is null)
            return Problem("No se pudo crear el paciente.");

        TempData["Exito"] = "Paciente creado correctamente.";
        return RedirectToAction(nameof(Detalle), new { id = paciente.Id });
    }

    [HttpGet]
    public async Task<IActionResult> Editar(int id)
    {
        var paciente = await _pacienteService.ObtenerPaciente(id);
        if (paciente is null)
            return NotFound();

        return View(paciente);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(int id, PacienteDto pacienteDto)
    {
        if (id != pacienteDto.Id)
            return BadRequest();

        if (!ModelState.IsValid)
            return View(pacienteDto);

        if (!await _pacienteService.UpdatePaciente(id, pacienteDto))
            return NotFound();

        TempData["Exito"] = "Paciente actualizado correctamente.";
        return RedirectToAction(nameof(Detalle), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Eliminar(int id)
    {
        var paciente = await _pacienteService.ObtenerPaciente(id);
        if (paciente is null)
            return NotFound();

        return View(paciente);
    }

    [HttpPost, ActionName("Eliminar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EliminarConfirmado(int id)
    {
        if (!await _pacienteService.BorrarPaciente(id))
            return NotFound();

        TempData["Exito"] = "Paciente eliminado.";
        return RedirectToAction(nameof(Index));
    }
}
