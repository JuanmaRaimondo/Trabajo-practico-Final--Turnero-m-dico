using Microsoft.AspNetCore.Mvc;
using trabajo_Final_turnero.Dtos;
using trabajo_Final_turnero.Service;

namespace trabajo_Final_turnero.Controllers;

public class MedicoController : Controller
{
    private readonly IMedicoService _medicoService;

    public MedicoController(IMedicoService medicoService)
    {
        _medicoService = medicoService;
    }

    public async Task<IActionResult> Index()
    {
        var medicos = await _medicoService.GetMedicos();
        return View(medicos);
    }

    public async Task<IActionResult> Detalle(int id)
    {
        var medico = await _medicoService.ObtenerMedico(id);
        if (medico is null)
            return NotFound();

        return View(medico);
    }

    [HttpGet]
    public IActionResult Crear()
    {
        return View(new MedicoDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(MedicoDto medicoDto)
    {
        if (!ModelState.IsValid)
            return View(medicoDto);

        var medico = await _medicoService.CrearMedico(medicoDto);
        if (medico is null)
            return Problem("No se pudo crear el médico.");

        TempData["Exito"] = "Médico creado correctamente.";
        return RedirectToAction(nameof(Detalle), new { id = medico.Id });
    }

    [HttpGet]
    public async Task<IActionResult> Editar(int id)
    {
        var medico = await _medicoService.ObtenerMedico(id);
        if (medico is null)
            return NotFound();

        return View(medico);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(int id, MedicoDto medicoDto)
    {
        if (id != medicoDto.Id)
            return BadRequest();

        if (!ModelState.IsValid)
            return View(medicoDto);

        if (!await _medicoService.UpdateMedico(id, medicoDto))
            return NotFound();

        TempData["Exito"] = "Médico actualizado correctamente.";
        return RedirectToAction(nameof(Detalle), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Eliminar(int id)
    {
        var medico = await _medicoService.ObtenerMedico(id);
        if (medico is null)
            return NotFound();

        return View(medico);
    }

    [HttpPost, ActionName("Eliminar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EliminarConfirmado(int id)
    {
        if (!await _medicoService.BorrarMedico(id))
            return NotFound();

        TempData["Exito"] = "Médico eliminado.";
        return RedirectToAction(nameof(Index));
    }
}
