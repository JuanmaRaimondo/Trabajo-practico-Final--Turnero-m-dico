using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using trabajo_Final_turnero.Models;
using trabajo_Final_turnero.Service;

namespace trabajo_Final_turnero.Controllers;

public class HomeController : Controller
{
    private readonly ITurnoService _turnoService;
    private readonly IMedicoService _medicoService;
    private readonly IPacienteService _pacienteService;

    public HomeController(ITurnoService turnoService, IMedicoService medicoService, IPacienteService pacienteService)
    {
        _turnoService = turnoService;
        _medicoService = medicoService;
        _pacienteService = pacienteService;
    }

    // El inicio solo arma un resumen usando los servicios: no accede a la base directamente.
    public async Task<IActionResult> Index()
    {
        var turnos = await _turnoService.BuscarAsync(null, null, null);
        var medicos = await _medicoService.GetMedicos();
        var pacientes = await _pacienteService.GetPacientes();

        var ahora = DateTime.Now;
        var pendientes = turnos
            .Where(t => t.Estado == EstadoTurno.Reservado && t.FechaHora >= ahora)
            .OrderBy(t => t.FechaHora)
            .ToList();

        var modelo = new InicioViewModel
        {
            TurnosDeHoy = turnos.Count(t => t.FechaHora.Date == DateTime.Today && t.Estado != EstadoTurno.Cancelado),
            TurnosPendientes = pendientes.Count,
            CantidadMedicos = medicos.Count(),
            CantidadPacientes = pacientes.Count(),
            ProximosTurnos = pendientes.Take(5).ToList()
        };

        return View(modelo);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
