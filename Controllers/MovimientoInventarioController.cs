using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SalonBelleza.Data;
using SalonBelleza.Models;
using SalonBelleza.Filtros;

[RolAuthorize(Rol.Administrador)]
public class MovimientoInventarioController : Controller
{
    private readonly ApplicationDbContext _context;

    public MovimientoInventarioController(
        ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var movimientos = await _context.MovimientosInventario
            .Include(m => m.Producto)
            .OrderByDescending(m => m.Fecha)
            .ToListAsync();

        return View(movimientos);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var movimiento = await _context.MovimientosInventario
            .Include(m => m.Producto)
            .FirstOrDefaultAsync(m =>
                m.MovimientoInventarioId == id);

        if (movimiento == null)
        {
            return NotFound();
        }

        return View(movimiento);
    }

    public IActionResult Create()
    {
        CargarProductos();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("MovimientoInventarioId,ProductoId,TipoMovimiento,Cantidad,Fecha,Detalle")]
        MovimientoInventario movimiento)
    {
        if (movimiento.Cantidad <= 0)
        {
            ModelState.AddModelError(
                "Cantidad",
                "La cantidad debe ser mayor que cero.");
        }

        if (movimiento.TipoMovimiento != "Entrada" &&
            movimiento.TipoMovimiento != "Salida")
        {
            ModelState.AddModelError(
                "TipoMovimiento",
                "Seleccione un tipo de movimiento válido.");
        }

        var producto = await _context.Productos
            .FindAsync(movimiento.ProductoId);

        if (producto == null)
        {
            ModelState.AddModelError(
                "ProductoId",
                "El producto seleccionado no existe.");
        }

        if (producto != null &&
            movimiento.TipoMovimiento == "Salida" &&
            movimiento.Cantidad > producto.CantidadDisponible)
        {
            ModelState.AddModelError(
                "Cantidad",
                "No hay suficientes existencias para realizar esta salida.");
        }

        if (ModelState.IsValid && producto != null)
        {
            AplicarMovimiento(producto, movimiento);

            _context.MovimientosInventario.Add(movimiento);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        CargarProductos(movimiento.ProductoId);

        return View(movimiento);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var movimiento = await _context.MovimientosInventario
            .FindAsync(id);

        if (movimiento == null)
        {
            return NotFound();
        }

        CargarProductos(movimiento.ProductoId);

        return View(movimiento);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int? id,
        [Bind("MovimientoInventarioId,ProductoId,TipoMovimiento,Cantidad,Fecha,Detalle")]
        MovimientoInventario movimiento)
    {
        if (id != movimiento.MovimientoInventarioId)
        {
            return NotFound();
        }

        if (movimiento.Cantidad <= 0)
        {
            ModelState.AddModelError(
                "Cantidad",
                "La cantidad debe ser mayor que cero.");
        }

        if (movimiento.TipoMovimiento != "Entrada" &&
            movimiento.TipoMovimiento != "Salida")
        {
            ModelState.AddModelError(
                "TipoMovimiento",
                "Seleccione un tipo de movimiento válido.");
        }

        var movimientoAnterior =
            await _context.MovimientosInventario
                .AsNoTracking()
                .FirstOrDefaultAsync(m =>
                    m.MovimientoInventarioId ==
                    movimiento.MovimientoInventarioId);

        if (movimientoAnterior == null)
        {
            return NotFound();
        }

        var productoAnterior = await _context.Productos
            .FindAsync(movimientoAnterior.ProductoId);

        var productoNuevo = await _context.Productos
            .FindAsync(movimiento.ProductoId);

        if (productoAnterior == null ||
            productoNuevo == null)
        {
            ModelState.AddModelError(
                "",
                "No se encontró el producto seleccionado.");
        }

        if (ModelState.IsValid &&
            productoAnterior != null &&
            productoNuevo != null)
        {
            RevertirMovimiento(
                productoAnterior,
                movimientoAnterior);

            if (productoNuevo.CantidadDisponible < 0)
            {
                AplicarMovimiento(
                    productoAnterior,
                    movimientoAnterior);

                ModelState.AddModelError(
                    "",
                    "No se puede modificar el movimiento porque " +
                    "dejaría el inventario en negativo.");
            }
            else if (movimiento.TipoMovimiento == "Salida" &&
                     movimiento.Cantidad >
                     productoNuevo.CantidadDisponible)
            {
                AplicarMovimiento(
                    productoAnterior,
                    movimientoAnterior);

                ModelState.AddModelError(
                    "Cantidad",
                    "No hay suficientes existencias para esta salida.");
            }
            else
            {
                AplicarMovimiento(
                    productoNuevo,
                    movimiento);

                movimientoAnterior.ProductoId =
                    movimiento.ProductoId;

                movimientoAnterior.TipoMovimiento =
                    movimiento.TipoMovimiento;

                movimientoAnterior.Cantidad =
                    movimiento.Cantidad;

                movimientoAnterior.Fecha =
                    movimiento.Fecha;

                movimientoAnterior.Detalle =
                    movimiento.Detalle;

                _context.MovimientosInventario.Update(
                    movimientoAnterior);

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
        }

        CargarProductos(movimiento.ProductoId);

        return View(movimiento);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var movimiento = await _context.MovimientosInventario
            .Include(m => m.Producto)
            .FirstOrDefaultAsync(m =>
                m.MovimientoInventarioId == id);

        if (movimiento == null)
        {
            return NotFound();
        }

        return View(movimiento);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var movimiento =
            await _context.MovimientosInventario.FindAsync(id);

        if (movimiento != null)
        {
            var producto = await _context.Productos
                .FindAsync(movimiento.ProductoId);

            if (producto != null)
            {
                if (movimiento.TipoMovimiento == "Entrada" &&
                    producto.CantidadDisponible <
                    movimiento.Cantidad)
                {
                    TempData["Error"] =
                        "No se puede eliminar el movimiento porque " +
                        "dejaría el inventario en negativo.";

                    return RedirectToAction(nameof(Index));
                }

                RevertirMovimiento(producto, movimiento);
            }

            _context.MovimientosInventario.Remove(movimiento);

            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private void AplicarMovimiento(
        Producto producto,
        MovimientoInventario movimiento)
    {
        if (movimiento.TipoMovimiento == "Entrada")
        {
            producto.CantidadDisponible += movimiento.Cantidad;
        }
        else if (movimiento.TipoMovimiento == "Salida")
        {
            producto.CantidadDisponible -= movimiento.Cantidad;
        }
    }

    private void RevertirMovimiento(
        Producto producto,
        MovimientoInventario movimiento)
    {
        if (movimiento.TipoMovimiento == "Entrada")
        {
            producto.CantidadDisponible -= movimiento.Cantidad;
        }
        else if (movimiento.TipoMovimiento == "Salida")
        {
            producto.CantidadDisponible += movimiento.Cantidad;
        }
    }

    private void CargarProductos(int? seleccionado = null)
    {
        ViewBag.ProductoId = new SelectList(
            _context.Productos
                .OrderBy(p => p.Nombre)
                .ToList(),
            "ProductoId",
            "Nombre",
            seleccionado);
    }

    private bool MovimientoInventarioExists(int id)
    {
        return _context.MovimientosInventario
            .Any(m => m.MovimientoInventarioId == id);
    }
}