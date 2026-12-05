using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SalonBelleza.Data;
using SalonBelleza.Models;
using SalonBelleza.Filtros;

[RolAuthorize(
    Rol.Administrador,
    Rol.Recepcion)]
public class VentaController : Controller
{
    private readonly ApplicationDbContext _context;

    public VentaController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var ventas = await _context.Ventas
            .Include(v => v.Cliente)
            .Include(v => v.Detalles)
            .Include(v => v.Pagos)
            .ToListAsync();

        return View(ventas);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var venta = await _context.Ventas
            .Include(v => v.Cliente)
            .Include(v => v.Detalles)
                .ThenInclude(d => d.Producto)
            .Include(v => v.Detalles)
                .ThenInclude(d => d.Servicio)
            .Include(v => v.Pagos)
            .FirstOrDefaultAsync(v => v.VentaId == id);

        if (venta == null)
        {
            return NotFound();
        }

        return View(venta);
    }

    public IActionResult Create()
    {
        CargarClientes();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("VentaId,ClienteId,Fecha,Subtotal,Total,Estado")]
    Venta venta,
        string accion)
    {
        if (ModelState.IsValid)
        {
            _context.Ventas.Add(venta);

            await _context.SaveChangesAsync();

            if (accion == "producto")
            {
                return RedirectToAction(
                    "Create",
                    "DetalleVenta",
                    new
                    {
                        ventaId = venta.VentaId
                    });
            }

            return RedirectToAction(nameof(Index));
        }

        CargarClientes(venta.ClienteId);

        return View(venta);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var venta = await _context.Ventas.FindAsync(id);

        if (venta == null)
        {
            return NotFound();
        }

        CargarClientes(venta.ClienteId);
        return View(venta);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int? id,
        [Bind("VentaId,ClienteId,Fecha,Subtotal,Total,Estado")]
        Venta venta)
    {
        if (id != venta.VentaId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            _context.Ventas.Update(venta);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        CargarClientes(venta.ClienteId);
        return View(venta);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var venta = await _context.Ventas
            .Include(v => v.Cliente)
            .FirstOrDefaultAsync(v => v.VentaId == id);

        if (venta == null)
        {
            return NotFound();
        }

        return View(venta);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var venta = await _context.Ventas.FindAsync(id);

        if (venta == null)
        {
            return NotFound();
        }

        var tieneDetalles = await _context.DetallesVenta
            .AnyAsync(d => d.VentaId == id);

        var tienePagos = await _context.Pagos
            .AnyAsync(p => p.VentaId == id);

        if (tieneDetalles || tienePagos)
        {
            TempData["Error"] =
                "No se puede eliminar esta venta porque tiene detalles o pagos registrados.";

            return RedirectToAction(nameof(Index));
        }

        _context.Ventas.Remove(venta);
        await _context.SaveChangesAsync();

        TempData["Mensaje"] = "Venta eliminada correctamente.";

        return RedirectToAction(nameof(Index));
    }

    private void CargarClientes(int? seleccionado = null)
    {
        ViewBag.ClienteId = new SelectList(
            _context.Clientes.OrderBy(c => c.NombreCompleto),
            "ClienteId",
            "NombreCompleto",
            seleccionado);
    }

    private bool VentaExists(int id)
    {
        return _context.Ventas.Any(v => v.VentaId == id);
    }
}