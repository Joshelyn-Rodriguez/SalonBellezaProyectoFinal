using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SalonBelleza.Data;
using SalonBelleza.Models;
using SalonBelleza.Filtros;

[RolAuthorize(
    Rol.Administrador,
    Rol.Recepcion,
    Rol.Colaborador)]
public class RecordatorioController : Controller
{
    private readonly ApplicationDbContext _context;

    public RecordatorioController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var recordatorios = await _context.Recordatorios
            .Include(r => r.Cita)
                .ThenInclude(c => c.Cliente)
            .Include(r => r.Cita)
                .ThenInclude(c => c.Servicio)
            .ToListAsync();

        return View(recordatorios);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var recordatorio = await _context.Recordatorios
            .Include(r => r.Cita)
                .ThenInclude(c => c.Cliente)
            .Include(r => r.Cita)
                .ThenInclude(c => c.Servicio)
            .Include(r => r.Cita)
                .ThenInclude(c => c.Empleado)
            .FirstOrDefaultAsync(r => r.RecordatorioId == id);

        if (recordatorio == null)
        {
            return NotFound();
        }

        return View(recordatorio);
    }

    public async Task<IActionResult> Create()
    {
        await CargarCitas();

        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("RecordatorioId,CitaId,FechaEnvio,Mensaje,Estado")]
        Recordatorio recordatorio)
    {
        if (ModelState.IsValid)
        {
            _context.Recordatorios.Add(recordatorio);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        await CargarCitas(recordatorio.CitaId);

        return View(recordatorio);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var recordatorio =
            await _context.Recordatorios.FindAsync(id);

        if (recordatorio == null)
        {
            return NotFound();
        }

        await CargarCitas(recordatorio.CitaId);

        return View(recordatorio);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int? id,
        [Bind("RecordatorioId,CitaId,FechaEnvio,Mensaje,Estado")]
        Recordatorio recordatorio)
    {
        if (id != recordatorio.RecordatorioId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            _context.Recordatorios.Update(recordatorio);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        await CargarCitas(recordatorio.CitaId);

        return View(recordatorio);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var recordatorio = await _context.Recordatorios
            .Include(r => r.Cita)
                .ThenInclude(c => c.Cliente)
            .Include(r => r.Cita)
                .ThenInclude(c => c.Servicio)
            .FirstOrDefaultAsync(r => r.RecordatorioId == id);

        if (recordatorio == null)
        {
            return NotFound();
        }

        return View(recordatorio);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var recordatorio =
            await _context.Recordatorios.FindAsync(id);

        if (recordatorio != null)
        {
            _context.Recordatorios.Remove(recordatorio);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task CargarCitas(int? seleccionada = null)
    {
        var citas = await _context.Citas
            .Include(c => c.Cliente)
            .Include(c => c.Servicio)
            .OrderByDescending(c => c.Fecha)
            .ToListAsync();

        ViewBag.CitaId = citas.Select(c => new SelectListItem
        {
            Value = c.CitaId.ToString(),

            Text =
                $"Cita #{c.CitaId} | " +
                $"{c.Fecha:dd/MM/yyyy} | " +
                $"{c.Cliente?.NombreCompleto ?? "Sin cliente"} | " +
                $"{c.Servicio?.Nombre ?? "Sin servicio"}",

            Selected = c.CitaId == seleccionada
        }).ToList();
    }

    private bool RecordatorioExists(int id)
    {
        return _context.Recordatorios
            .Any(r => r.RecordatorioId == id);
    }
}