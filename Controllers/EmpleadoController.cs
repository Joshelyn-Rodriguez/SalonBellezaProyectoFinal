using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalonBelleza.Data;
using SalonBelleza.Models;
using SalonBelleza.Filtros;

[RolAuthorize(Rol.Administrador)]
public class EmpleadoController : Controller
{
    private readonly ApplicationDbContext _context;

    public EmpleadoController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _context.Empleados.ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var empleado = await _context.Empleados
            .Include(e => e.Citas)
            .FirstOrDefaultAsync(e => e.EmpleadoId == id);

        if (empleado == null)
        {
            return NotFound();
        }

        return View(empleado);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("EmpleadoId,NombreCompleto,Identificacion,Telefono,Correo,Puesto")]
        Empleado empleado)
    {
        if (ModelState.IsValid)
        {
            _context.Empleados.Add(empleado);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        return View(empleado);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var empleado = await _context.Empleados.FindAsync(id);

        if (empleado == null)
        {
            return NotFound();
        }

        return View(empleado);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int? id,
        [Bind("EmpleadoId,NombreCompleto,Identificacion,Telefono,Correo,Puesto")]
        Empleado empleado)
    {
        if (id != empleado.EmpleadoId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            _context.Empleados.Update(empleado);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        return View(empleado);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var empleado = await _context.Empleados
            .FirstOrDefaultAsync(e => e.EmpleadoId == id);

        if (empleado == null)
        {
            return NotFound();
        }

        return View(empleado);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var empleado = await _context.Empleados.FindAsync(id);

        if (empleado == null)
        {
            return NotFound();
        }

        var tieneCitas = await _context.Citas
            .AnyAsync(c => c.EmpleadoId == id);

        if (tieneCitas)
        {
            TempData["Error"] =
                "No se puede eliminar este colaborador porque tiene citas registradas.";

            return RedirectToAction(nameof(Index));
        }

        _context.Empleados.Remove(empleado);
        await _context.SaveChangesAsync();

        TempData["Mensaje"] = "Colaborador eliminado correctamente.";

        return RedirectToAction(nameof(Index));
    }

    private bool EmpleadoExists(int id)
    {
        return _context.Empleados.Any(e => e.EmpleadoId == id);
    }
}