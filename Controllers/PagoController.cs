using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SalonBelleza.Data;
using SalonBelleza.Models;
using SalonBelleza.Filtros;

namespace SalonBelleza.Controllers
{
    [RolAuthorize(
        Rol.Administrador,
        Rol.Recepcion)]
    public class PagoController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PagoController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var pagos = await _context.Pagos
                .Include(p => p.Venta)
                .ThenInclude(v => v.Cliente)
                .ToListAsync();

            return View(pagos);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pago = await _context.Pagos
                .Include(p => p.Venta)
                .ThenInclude(v => v.Cliente)
                .FirstOrDefaultAsync(p => p.PagoId == id);

            if (pago == null)
            {
                return NotFound();
            }

            return View(pago);
        }

        public async Task<IActionResult> Create()
        {
            await CargarVentas();

            var pago = new Pago
            {
                Fecha = DateTime.Today,
                Estado = "Completado"
            };

            return View(pago);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("PagoId,VentaId,Monto,Fecha,MetodoPago,Estado")]
            Pago pago)
        {
            ModelState.Remove(nameof(Pago.Venta));
            ModelState.Remove(nameof(Pago.Estado));

            pago.Estado = "Completado";

            if (pago.VentaId <= 0)
            {
                ModelState.AddModelError(
                    "VentaId",
                    "Debe seleccionar una venta.");
            }

            if (pago.Monto <= 0)
            {
                ModelState.AddModelError(
                    "Monto",
                    "El monto debe ser mayor que cero.");
            }

            if (string.IsNullOrWhiteSpace(pago.MetodoPago))
            {
                ModelState.AddModelError(
                    "MetodoPago",
                    "Debe seleccionar un método de pago.");
            }

            var venta = await _context.Ventas
                .FirstOrDefaultAsync(v =>
                    v.VentaId == pago.VentaId);

            if (venta == null)
            {
                ModelState.AddModelError(
                    "VentaId",
                    "La venta seleccionada no existe.");
            }
            else
            {
                var pagosAnteriores = await _context.Pagos
                    .Where(p =>
                        p.VentaId == pago.VentaId &&
                        p.Estado != "Anulado")
                    .SumAsync(p => p.Monto);

                if (pagosAnteriores + pago.Monto > venta.Total)
                {
                    var disponible = venta.Total - pagosAnteriores;

                    ModelState.AddModelError(
                        "Monto",
                        $"El monto máximo permitido es ₡{disponible:N2}.");
                }
            }

            if (!ModelState.IsValid)
            {
                await CargarVentas(pago.VentaId);
                return View(pago);
            }

            _context.Pagos.Add(pago);

            await _context.SaveChangesAsync();

            await ActualizarEstadoVenta(pago.VentaId);

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pago = await _context.Pagos
                .FindAsync(id);

            if (pago == null)
            {
                return NotFound();
            }

            await CargarVentas(pago.VentaId);

            return View(pago);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("PagoId,VentaId,Monto,Fecha,MetodoPago,Estado")]
            Pago pago)
        {
            if (id != pago.PagoId)
            {
                return NotFound();
            }

            ModelState.Remove(nameof(Pago.Venta));
            ModelState.Remove(nameof(Pago.Estado));

            pago.Estado = "Completado";

            if (pago.VentaId <= 0)
            {
                ModelState.AddModelError(
                    "VentaId",
                    "Debe seleccionar una venta.");
            }

            if (pago.Monto <= 0)
            {
                ModelState.AddModelError(
                    "Monto",
                    "El monto debe ser mayor que cero.");
            }

            var venta = await _context.Ventas
                .FirstOrDefaultAsync(v =>
                    v.VentaId == pago.VentaId);

            if (venta == null)
            {
                ModelState.AddModelError(
                    "VentaId",
                    "La venta seleccionada no existe.");
            }
            else
            {
                var otrosPagos = await _context.Pagos
                    .Where(p =>
                        p.VentaId == pago.VentaId &&
                        p.PagoId != pago.PagoId &&
                        p.Estado != "Anulado")
                    .SumAsync(p => p.Monto);

                if (otrosPagos + pago.Monto > venta.Total)
                {
                    var disponible = venta.Total - otrosPagos;

                    ModelState.AddModelError(
                        "Monto",
                        $"El monto máximo permitido es ₡{disponible:N2}.");
                }
            }

            if (!ModelState.IsValid)
            {
                await CargarVentas(pago.VentaId);
                return View(pago);
            }

            _context.Pagos.Update(pago);

            await _context.SaveChangesAsync();

            await ActualizarEstadoVenta(pago.VentaId);

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pago = await _context.Pagos
                .Include(p => p.Venta)
                .ThenInclude(v => v.Cliente)
                .FirstOrDefaultAsync(p =>
                    p.PagoId == id);

            if (pago == null)
            {
                return NotFound();
            }

            return View(pago);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var pago = await _context.Pagos
                .FindAsync(id);

            if (pago == null)
            {
                return NotFound();
            }

            int ventaId = pago.VentaId;

            _context.Pagos.Remove(pago);

            await _context.SaveChangesAsync();

            await ActualizarEstadoVenta(ventaId);

            return RedirectToAction(nameof(Index));
        }

        private async Task CargarVentas(int? ventaSeleccionada = null)
        {
            var ventas = await _context.Ventas
                .Include(v => v.Cliente)
                .OrderByDescending(v => v.Fecha)
                .ToListAsync();

            var opciones = ventas.Select(v => new
            {
                VentaId = v.VentaId,

                Texto =
                    $"Venta #{v.VentaId} | " +
                    $"Cliente: {v.Cliente?.NombreCompleto ?? "Sin cliente"} | " +
                    $"Total: ₡ {v.Total:N2}"
            });

            ViewBag.VentaId = new SelectList(
                opciones,
                "VentaId",
                "Texto",
                ventaSeleccionada);
        }

        private async Task ActualizarEstadoVenta(int ventaId)
        {
            var venta = await _context.Ventas
                .FindAsync(ventaId);

            if (venta == null)
            {
                return;
            }

            var totalPagado = await _context.Pagos
                .Where(p =>
                    p.VentaId == ventaId &&
                    p.Estado != "Anulado")
                .SumAsync(p => p.Monto);

            if (totalPagado >= venta.Total)
            {
                venta.Estado = "Pagada";
            }
            else if (totalPagado > 0)
            {
                venta.Estado = "Pago parcial";
            }
            else
            {
                venta.Estado = "Pendiente";
            }

            await _context.SaveChangesAsync();
        }
    }
}