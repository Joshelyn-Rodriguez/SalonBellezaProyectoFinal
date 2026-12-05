using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SalonBelleza.Data;
using SalonBelleza.Filtros;
using SalonBelleza.Models;

namespace SalonBelleza.Controllers
{
    [RolAuthorize(Rol.Administrador, Rol.Recepcion)]
    public class DetalleVentaController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DetalleVentaController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var detalles = await _context.DetallesVenta
                .Include(d => d.Venta)
                .Include(d => d.Producto)
                .Include(d => d.Servicio)
                .ToListAsync();

            return View(detalles);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detalle = await _context.DetallesVenta
                .Include(d => d.Venta)
                .Include(d => d.Producto)
                .Include(d => d.Servicio)
                .FirstOrDefaultAsync(d =>
                    d.DetalleVentaId == id);

            if (detalle == null)
            {
                return NotFound();
            }

            return View(detalle);
        }

        public async Task<IActionResult> Create(int? ventaId)
        {
            await CargarListas(ventaId, null, null);

            var detalle = new DetalleVenta
            {
                VentaId = ventaId ?? 0,
                Cantidad = 1
            };

            return View(detalle);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("DetalleVentaId,VentaId,ProductoId,ServicioId,Cantidad")]
            DetalleVenta detalle)
        {
            ValidarSeleccion(detalle);

            Producto? producto = null;

            if (detalle.ProductoId.HasValue)
            {
                producto = await _context.Productos
                    .FindAsync(detalle.ProductoId.Value);

                if (producto == null)
                {
                    ModelState.AddModelError(
                        "",
                        "El producto seleccionado no existe.");
                }
                else if (detalle.Cantidad > producto.CantidadDisponible)
                {
                    ModelState.AddModelError(
                        "Cantidad",
                        "No hay suficientes existencias disponibles.");
                }
            }

            var precio = await ObtenerPrecio(detalle);

            if (precio == null)
            {
                ModelState.AddModelError(
                    "",
                    "No se pudo obtener el precio seleccionado.");
            }

            if (ModelState.IsValid && precio.HasValue)
            {
                detalle.PrecioUnitario = precio.Value;
                detalle.Subtotal =
                    detalle.Cantidad * detalle.PrecioUnitario;

                _context.DetallesVenta.Add(detalle);

                if (producto != null)
                {
                    producto.CantidadDisponible -= detalle.Cantidad;

                    var movimiento = new MovimientoInventario
                    {
                        ProductoId = producto.ProductoId,
                        TipoMovimiento = "Salida",
                        Cantidad = detalle.Cantidad,
                        Fecha = DateTime.Now,
                        Detalle = $"Salida por venta #{detalle.VentaId}"
                    };

                    _context.MovimientosInventario.Add(movimiento);
                }

                await _context.SaveChangesAsync();

                await ActualizarTotalesVenta(detalle.VentaId);

                return RedirectToAction(
                    "Details",
                    "Venta",
                    new { id = detalle.VentaId });
            }

            await CargarListas(
                detalle.VentaId,
                detalle.ProductoId,
                detalle.ServicioId);

            return View(detalle);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detalle = await _context.DetallesVenta
                .FindAsync(id);

            if (detalle == null)
            {
                return NotFound();
            }

            await CargarListas(
                detalle.VentaId,
                detalle.ProductoId,
                detalle.ServicioId);

            return View(detalle);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("DetalleVentaId,VentaId,ProductoId,ServicioId,Cantidad")]
            DetalleVenta detalle)
        {
            if (id != detalle.DetalleVentaId)
            {
                return NotFound();
            }

            ValidarSeleccion(detalle);

            var detalleAnterior = await _context.DetallesVenta
                .AsNoTracking()
                .FirstOrDefaultAsync(d =>
                    d.DetalleVentaId == detalle.DetalleVentaId);

            if (detalleAnterior == null)
            {
                return NotFound();
            }

            Producto? productoAnterior = null;
            Producto? productoNuevo = null;

            if (detalleAnterior.ProductoId.HasValue)
            {
                productoAnterior = await _context.Productos
                    .FindAsync(detalleAnterior.ProductoId.Value);
            }

            if (detalle.ProductoId.HasValue)
            {
                productoNuevo = await _context.Productos
                    .FindAsync(detalle.ProductoId.Value);

                if (productoNuevo == null)
                {
                    ModelState.AddModelError(
                        "",
                        "El producto seleccionado no existe.");
                }
                else
                {
                    var existenciasDisponibles =
                        productoNuevo.CantidadDisponible;

                    if (productoAnterior != null &&
                        productoAnterior.ProductoId ==
                        productoNuevo.ProductoId)
                    {
                        existenciasDisponibles +=
                            detalleAnterior.Cantidad;
                    }

                    if (detalle.Cantidad > existenciasDisponibles)
                    {
                        ModelState.AddModelError(
                            "Cantidad",
                            "No hay suficientes existencias disponibles.");
                    }
                }
            }

            var precio = await ObtenerPrecio(detalle);

            if (precio == null)
            {
                ModelState.AddModelError(
                    "",
                    "No se pudo obtener el precio seleccionado.");
            }

            if (ModelState.IsValid && precio.HasValue)
            {
                detalle.PrecioUnitario = precio.Value;
                detalle.Subtotal =
                    detalle.Cantidad * detalle.PrecioUnitario;

                if (productoAnterior != null)
                {
                    productoAnterior.CantidadDisponible +=
                        detalleAnterior.Cantidad;

                    var movimientoEntrada =
                        new MovimientoInventario
                        {
                            ProductoId =
                                productoAnterior.ProductoId,
                            TipoMovimiento = "Entrada",
                            Cantidad =
                                detalleAnterior.Cantidad,
                            Fecha = DateTime.Now,
                            Detalle =
                                $"Devolución por edición de venta #{detalle.VentaId}"
                        };

                    _context.MovimientosInventario.Add(
                        movimientoEntrada);
                }

                if (productoNuevo != null)
                {
                    productoNuevo.CantidadDisponible -=
                        detalle.Cantidad;

                    var movimientoSalida =
                        new MovimientoInventario
                        {
                            ProductoId =
                                productoNuevo.ProductoId,
                            TipoMovimiento = "Salida",
                            Cantidad = detalle.Cantidad,
                            Fecha = DateTime.Now,
                            Detalle =
                                $"Salida por edición de venta #{detalle.VentaId}"
                        };

                    _context.MovimientosInventario.Add(
                        movimientoSalida);
                }

                _context.DetallesVenta.Update(detalle);

                await _context.SaveChangesAsync();

                await ActualizarTotalesVenta(detalle.VentaId);

                return RedirectToAction(
                    "Details",
                    "Venta",
                    new { id = detalle.VentaId });
            }

            await CargarListas(
                detalle.VentaId,
                detalle.ProductoId,
                detalle.ServicioId);

            return View(detalle);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var detalle = await _context.DetallesVenta
                .Include(d => d.Venta)
                .Include(d => d.Producto)
                .Include(d => d.Servicio)
                .FirstOrDefaultAsync(d =>
                    d.DetalleVentaId == id);

            if (detalle == null)
            {
                return NotFound();
            }

            return View(detalle);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var detalle = await _context.DetallesVenta
                .FirstOrDefaultAsync(d =>
                    d.DetalleVentaId == id);

            if (detalle == null)
            {
                return NotFound();
            }

            if (detalle.ProductoId.HasValue)
            {
                var producto = await _context.Productos
                    .FindAsync(detalle.ProductoId.Value);

                if (producto != null)
                {
                    producto.CantidadDisponible +=
                        detalle.Cantidad;

                    var movimiento = new MovimientoInventario
                    {
                        ProductoId = producto.ProductoId,
                        TipoMovimiento = "Entrada",
                        Cantidad = detalle.Cantidad,
                        Fecha = DateTime.Now,
                        Detalle =
                            $"Devolución por eliminación de venta #{detalle.VentaId}"
                    };

                    _context.MovimientosInventario.Add(movimiento);
                }
            }

            var ventaId = detalle.VentaId;

            _context.DetallesVenta.Remove(detalle);

            await _context.SaveChangesAsync();

            await ActualizarTotalesVenta(ventaId);

            return RedirectToAction(
                "Details",
                "Venta",
                new { id = ventaId });
        }

        private void ValidarSeleccion(DetalleVenta detalle)
        {
            if (!detalle.ProductoId.HasValue &&
                !detalle.ServicioId.HasValue)
            {
                ModelState.AddModelError(
                    "",
                    "Debe seleccionar un producto o un servicio.");
            }

            if (detalle.ProductoId.HasValue &&
                detalle.ServicioId.HasValue)
            {
                ModelState.AddModelError(
                    "",
                    "Seleccione solamente un producto o un servicio.");
            }

            if (detalle.Cantidad <= 0)
            {
                ModelState.AddModelError(
                    "Cantidad",
                    "La cantidad debe ser mayor que cero.");
            }
        }

        private async Task<decimal?> ObtenerPrecio(
            DetalleVenta detalle)
        {
            if (detalle.ProductoId.HasValue)
            {
                var producto = await _context.Productos
                    .FindAsync(detalle.ProductoId.Value);

                return producto?.PrecioVenta;
            }

            if (detalle.ServicioId.HasValue)
            {
                var servicio = await _context.Servicios
                    .FindAsync(detalle.ServicioId.Value);

                return servicio?.Precio;
            }

            return null;
        }

        private async Task ActualizarTotalesVenta(int ventaId)
        {
            var venta = await _context.Ventas
                .FindAsync(ventaId);

            if (venta == null)
            {
                return;
            }

            var subtotal = await _context.DetallesVenta
                .Where(d => d.VentaId == ventaId)
                .SumAsync(d => d.Subtotal);

            venta.Subtotal = subtotal;
            venta.Total = subtotal;

            await _context.SaveChangesAsync();
        }

        private async Task CargarListas(
            int? ventaSeleccionada,
            int? productoSeleccionado,
            int? servicioSeleccionado)
        {
            var ventas = await _context.Ventas
                .OrderByDescending(v => v.Fecha)
                .ToListAsync();

            var productos = await _context.Productos
                .OrderBy(p => p.Nombre)
                .ToListAsync();

            var servicios = await _context.Servicios
                .OrderBy(s => s.Nombre)
                .ToListAsync();

            ViewBag.VentaId = new SelectList(
                ventas,
                "VentaId",
                "VentaId",
                ventaSeleccionada);

            ViewBag.ProductoId = new SelectList(
                productos,
                "ProductoId",
                "Nombre",
                productoSeleccionado);

            ViewBag.ServicioId = new SelectList(
                servicios,
                "ServicioId",
                "Nombre",
                servicioSeleccionado);
        }
    }
}