using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalonBelleza.Data;
using SalonBelleza.Models;
using SalonBelleza.Filtros;

[RolAuthorize(Rol.Administrador)]
public class ProductoController : Controller
{
    private readonly ApplicationDbContext _context;

    public ProductoController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? buscar)
    {
        var productos = _context.Productos.AsQueryable();

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            productos = productos.Where(p =>
                p.Nombre.Contains(buscar) ||
                p.Descripcion.Contains(buscar));
        }

        ViewBag.Buscar = buscar;

        return View(await productos.ToListAsync());
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var producto = await _context.Productos
            .FirstOrDefaultAsync(p => p.ProductoId == id);

        if (producto == null)
        {
            return NotFound();
        }

        return View(producto);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("ProductoId,Nombre,Descripcion,PrecioCompra,PrecioVenta,CantidadDisponible")]
        Producto producto)
    {
        if (ModelState.IsValid)
        {
            _context.Productos.Add(producto);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        return View(producto);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var producto = await _context.Productos.FindAsync(id);

        if (producto == null)
        {
            return NotFound();
        }

        return View(producto);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int? id,
        [Bind("ProductoId,Nombre,Descripcion,PrecioCompra,PrecioVenta,CantidadDisponible")]
        Producto producto)
    {
        if (id != producto.ProductoId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            _context.Productos.Update(producto);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        return View(producto);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var producto = await _context.Productos
            .FirstOrDefaultAsync(p => p.ProductoId == id);

        if (producto == null)
        {
            return NotFound();
        }

        return View(producto);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var producto = await _context.Productos.FindAsync(id);

        if (producto == null)
        {
            return NotFound();
        }

        var tieneVentas = await _context.DetallesVenta
            .AnyAsync(d => d.ProductoId == id);

        var tieneMovimientos = await _context.MovimientosInventario
            .AnyAsync(m => m.ProductoId == id);

        if (tieneVentas || tieneMovimientos)
        {
            TempData["Error"] =
                "No se puede eliminar este producto porque tiene ventas o movimientos de inventario.";

            return RedirectToAction(nameof(Index));
        }

        _context.Productos.Remove(producto);
        await _context.SaveChangesAsync();

        TempData["Mensaje"] = "Producto eliminado correctamente.";

        return RedirectToAction(nameof(Index));
    }

    private bool ProductoExists(int id)
    {
        return _context.Productos.Any(p => p.ProductoId == id);
    }
}