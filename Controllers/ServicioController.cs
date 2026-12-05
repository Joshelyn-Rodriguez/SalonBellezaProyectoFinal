using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalonBelleza.Data;
using SalonBelleza.Filtros;
using SalonBelleza.Models;

[RolAuthorize()]
public class ServicioController : Controller
{
    private readonly ApplicationDbContext _context;

    public ServicioController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? buscar)
    {
        var servicios = _context.Servicios.AsQueryable();

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            servicios = servicios.Where(s =>
                s.Nombre.Contains(buscar) ||
                (s.Descripcion != null &&
                 s.Descripcion.Contains(buscar)));
        }

        ViewBag.Buscar = buscar;

        return View(await servicios.ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var servicio = await _context.Servicios
            .FirstOrDefaultAsync(s => s.ServicioId == id);

        if (servicio == null)
        {
            return NotFound();
        }

        return View(servicio);
    }

    [RolAuthorize(
        Rol.Administrador,
        Rol.Colaborador)]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RolAuthorize(
        Rol.Administrador,
        Rol.Colaborador)]
    public async Task<IActionResult> Create(
        [Bind("ServicioId,Nombre,Descripcion,DuracionMinutos,Precio")]
        Servicio servicio)
    {
        if (ModelState.IsValid)
        {
            _context.Servicios.Add(servicio);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        return View(servicio);
    }

    [RolAuthorize(
        Rol.Administrador,
        Rol.Colaborador)]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var servicio = await _context.Servicios
            .FindAsync(id);

        if (servicio == null)
        {
            return NotFound();
        }

        return View(servicio);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RolAuthorize(
        Rol.Administrador,
        Rol.Colaborador)]
    public async Task<IActionResult> Edit(
        int? id,
        [Bind("ServicioId,Nombre,Descripcion,DuracionMinutos,Precio")]
        Servicio servicio)
    {
        if (id != servicio.ServicioId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            _context.Servicios.Update(servicio);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        return View(servicio);
    }

    [RolAuthorize(
        Rol.Administrador,
        Rol.Colaborador)]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var servicio = await _context.Servicios
            .FirstOrDefaultAsync(s => s.ServicioId == id);

        if (servicio == null)
        {
            return NotFound();
        }

        return View(servicio);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [RolAuthorize(
    Rol.Administrador,
    Rol.Colaborador)]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var servicio = await _context.Servicios
            .FirstOrDefaultAsync(s => s.ServicioId == id);

        if (servicio == null)
        {
            return NotFound();
        }

        var tieneCitas = await _context.Citas
            .AnyAsync(c => c.ServicioId == id);

        var tieneDetallesVenta = await _context.DetallesVenta
            .AnyAsync(d => d.ServicioId == id);

        if (tieneCitas || tieneDetallesVenta)
        {
            TempData["Error"] =
                "No se puede eliminar este servicio porque está relacionado con citas o ventas.";

            return RedirectToAction(nameof(Index));
        }

        _context.Servicios.Remove(servicio);

        await _context.SaveChangesAsync();

        TempData["Mensaje"] = "Servicio eliminado correctamente.";

        return RedirectToAction(nameof(Index));
    }
}