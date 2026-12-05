using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalonBelleza.Data;
using SalonBelleza.Models;
using SalonBelleza.Filtros;

[RolAuthorize(
    Rol.Administrador,
    Rol.Recepcion,
    Rol.Colaborador)]
public class ClienteController : Controller
{
    private readonly ApplicationDbContext _context;

    public ClienteController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? buscar)
    {
        var clientes = _context.Clientes.AsQueryable();

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            clientes = clientes.Where(c =>
                c.NombreCompleto.Contains(buscar) ||
                c.Identificacion.Contains(buscar) ||
                c.Telefono.Contains(buscar));
        }

        ViewBag.Buscar = buscar;

        return View(await clientes.ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var cliente = await _context.Clientes
            .Include(c => c.Citas)
            .Include(c => c.Ventas)
            .FirstOrDefaultAsync(c => c.ClienteId == id);

        if (cliente == null)
        {
            return NotFound();
        }

        return View(cliente);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("ClienteId,NombreCompleto,Identificacion,Telefono,Correo,Observaciones")]
        Cliente cliente)
    {
        if (ModelState.IsValid)
        {
            _context.Clientes.Add(cliente);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        return View(cliente);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var cliente = await _context.Clientes.FindAsync(id);

        if (cliente == null)
        {
            return NotFound();
        }

        return View(cliente);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int? id,
        [Bind("ClienteId,NombreCompleto,Identificacion,Telefono,Correo,Observaciones")]
        Cliente cliente)
    {
        if (id != cliente.ClienteId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            _context.Clientes.Update(cliente);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        return View(cliente);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var cliente = await _context.Clientes
            .FirstOrDefaultAsync(c => c.ClienteId == id);

        if (cliente == null)
        {
            return NotFound();
        }

        return View(cliente);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var cliente = await _context.Clientes.FindAsync(id);

        if (cliente == null)
        {
            return NotFound();
        }

        var tieneCitas = await _context.Citas
            .AnyAsync(c => c.ClienteId == id);

        var tieneVentas = await _context.Ventas
            .AnyAsync(v => v.ClienteId == id);

        var tieneUsuario = await _context.Usuarios
            .AnyAsync(u => u.ClienteId == id);

        if (tieneCitas || tieneVentas || tieneUsuario)
        {
            TempData["Error"] =
                "No se puede eliminar este cliente porque tiene citas, ventas o un usuario relacionado.";

            return RedirectToAction(nameof(Index));
        }

        _context.Clientes.Remove(cliente);
        await _context.SaveChangesAsync();

        TempData["Mensaje"] = "Cliente eliminado correctamente.";

        return RedirectToAction(nameof(Index));
    }

    private bool ClienteExists(int id)
    {
        return _context.Clientes.Any(c => c.ClienteId == id);
    }
}