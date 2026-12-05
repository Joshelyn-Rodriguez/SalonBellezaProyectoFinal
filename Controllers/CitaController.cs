using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SalonBelleza.Data;
using SalonBelleza.Filtros;
using SalonBelleza.Models;

[RolAuthorize(
    Rol.Administrador,
    Rol.Recepcion,
    Rol.Colaborador)]
public class CitaController : Controller
{
    private readonly ApplicationDbContext _context;

    public CitaController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var citas = await _context.Citas
            .Include(c => c.Cliente)
            .Include(c => c.Servicio)
            .Include(c => c.Empleado)
            .ToListAsync();

        return View(citas);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var cita = await _context.Citas
            .Include(c => c.Cliente)
            .Include(c => c.Servicio)
            .Include(c => c.Empleado)
            .FirstOrDefaultAsync(c => c.CitaId == id);

        if (cita == null)
        {
            return NotFound();
        }

        return View(cita);
    }

    public IActionResult Create()
    {
        CargarListas();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
    [Bind("CitaId,ClienteId,ServicioId,EmpleadoId,Fecha,Hora,Estado,Observaciones")]
    Cita cita)
    {
        bool existeCita = await _context.Citas.AnyAsync(c =>
            c.EmpleadoId == cita.EmpleadoId &&
            c.Fecha.Date == cita.Fecha.Date &&
            c.Hora == cita.Hora &&
            c.Estado != "Cancelada");

        if (existeCita)
        {
            ModelState.AddModelError(
                "",
                "El empleado ya tiene una cita en esa fecha y hora.");
        }

        if (ModelState.IsValid)
        {
            _context.Citas.Add(cita);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        CargarListas(cita);
        return View(cita);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var cita = await _context.Citas.FindAsync(id);

        if (cita == null)
        {
            return NotFound();
        }

        CargarListas(cita);
        return View(cita);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int? id,
        [Bind("CitaId,ClienteId,ServicioId,EmpleadoId,Fecha,Hora,Estado,Observaciones")]
        Cita cita)
    {
        if (id != cita.CitaId)
        {
            return NotFound();
        }

        bool existeCita = await _context.Citas.AnyAsync(c =>
            c.CitaId != cita.CitaId &&
            c.EmpleadoId == cita.EmpleadoId &&
            c.Fecha.Date == cita.Fecha.Date &&
            c.Hora == cita.Hora &&
            c.Estado != "Cancelada");

        if (existeCita)
        {
            ModelState.AddModelError(
                "",
                "El empleado ya tiene otra cita en esa fecha y hora.");
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(cita);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CitaExists(cita.CitaId))
                {
                    return NotFound();
                }

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        CargarListas(cita);
        return View(cita);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var cita = await _context.Citas
            .Include(c => c.Cliente)
            .Include(c => c.Servicio)
            .Include(c => c.Empleado)
            .FirstOrDefaultAsync(c => c.CitaId == id);

        if (cita == null)
        {
            return NotFound();
        }

        return View(cita);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var cita = await _context.Citas.FindAsync(id);

        if (cita == null)
        {
            return NotFound();
        }

        var tieneRecordatorios = await _context.Recordatorios
            .AnyAsync(r => r.CitaId == id);

        if (tieneRecordatorios)
        {
            TempData["Error"] =
                "No se puede eliminar esta cita porque tiene recordatorios relacionados.";

            return RedirectToAction(nameof(Index));
        }

        _context.Citas.Remove(cita);
        await _context.SaveChangesAsync();

        TempData["Mensaje"] = "Cita eliminada correctamente.";

        return RedirectToAction(nameof(Index));
    }

    private void CargarListas(Cita? cita = null)
    {
        ViewBag.ClienteId = new SelectList(
            _context.Clientes.OrderBy(c => c.NombreCompleto),
            "ClienteId",
            "NombreCompleto",
            cita?.ClienteId);

        ViewBag.ServicioId = new SelectList(
            _context.Servicios.OrderBy(s => s.Nombre),
            "ServicioId",
            "Nombre",
            cita?.ServicioId);

        ViewBag.EmpleadoId = new SelectList(
            _context.Empleados.OrderBy(e => e.NombreCompleto),
            "EmpleadoId",
            "NombreCompleto",
            cita?.EmpleadoId);
    }

    private bool CitaExists(int id)
    {
        return _context.Citas.Any(c => c.CitaId == id);
    }
}