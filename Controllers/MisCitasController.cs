using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SalonBelleza.Data;
using SalonBelleza.Filtros;
using SalonBelleza.Models;

namespace SalonBelleza.Controllers
{
    [RolAuthorize(Rol.Cliente)]
    public class MisCitasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MisCitasController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var usuario = await ObtenerUsuarioActual();

            if (usuario == null)
            {
                return RedirectToAction("Index", "Login");
            }

            if (usuario.ClienteId == null)
            {
                return View("SinCliente");
            }

            var citas = await _context.Citas
                .Where(c => c.ClienteId == usuario.ClienteId)
                .Include(c => c.Servicio)
                .Include(c => c.Empleado)
                .OrderByDescending(c => c.Fecha)
                .ThenByDescending(c => c.Hora)
                .ToListAsync();

            return View(citas);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var usuario = await ObtenerUsuarioActual();

            if (usuario?.ClienteId == null)
            {
                return View("SinCliente");
            }

            var cita = await _context.Citas
                .Include(c => c.Servicio)
                .Include(c => c.Empleado)
                .FirstOrDefaultAsync(c =>
                    c.CitaId == id &&
                    c.ClienteId == usuario.ClienteId);

            if (cita == null)
            {
                return NotFound();
            }

            return View(cita);
        }

        public async Task<IActionResult> Create()
        {
            var usuario = await ObtenerUsuarioActual();

            if (usuario?.ClienteId == null)
            {
                return View("SinCliente");
            }

            await CargarListas();
            CargarHoras();

            var cita = new Cita
            {
                ClienteId = usuario.ClienteId.Value,
                Fecha = DateTime.Today,
                Hora = new TimeSpan(9, 0, 0),
                Estado = "Pendiente"
            };

            return View(cita);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("CitaId,ServicioId,EmpleadoId,Fecha,Hora,Observaciones")]
            Cita cita)
        {
            var usuario = await ObtenerUsuarioActual();

            if (usuario?.ClienteId == null)
            {
                return View("SinCliente");
            }

            ModelState.Remove(nameof(Cita.Cliente));
            ModelState.Remove(nameof(Cita.Estado));

            cita.ClienteId = usuario.ClienteId.Value;
            cita.Estado = "Pendiente";

            bool existeCita = await _context.Citas
                .AnyAsync(c =>
                    c.ServicioId == cita.ServicioId &&
                    c.Fecha.Date == cita.Fecha.Date &&
                    c.Hora == cita.Hora &&
                    c.Estado != "Cancelada");

            if (existeCita)
            {
                ModelState.AddModelError(
                    "",
                    "El servicio seleccionado ya está ocupado en esa fecha y hora. Seleccione otra hora.");
            }

            if (cita.Fecha.Date < DateTime.Today)
            {
                ModelState.AddModelError(
                    "Fecha",
                    "La fecha no puede ser anterior a hoy.");
            }

            if (ModelState.IsValid)
            {
                _context.Citas.Add(cita);

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            await CargarListas(
                cita.ServicioId,
                cita.EmpleadoId);

            CargarHoras(cita.Hora);

            return View(cita);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancelar(int id)
        {
            var usuario = await ObtenerUsuarioActual();

            if (usuario?.ClienteId == null)
            {
                return View("SinCliente");
            }

            var cita = await _context.Citas
                .FirstOrDefaultAsync(c =>
                    c.CitaId == id &&
                    c.ClienteId == usuario.ClienteId);

            if (cita == null)
            {
                return NotFound();
            }

            cita.Estado = "Cancelada";

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        private async Task<Usuario?> ObtenerUsuarioActual()
        {
            int? usuarioId =
                HttpContext.Session.GetInt32("UsuarioId");

            if (usuarioId == null)
            {
                return null;
            }

            return await _context.Usuarios
                .FirstOrDefaultAsync(u =>
                    u.UsuarioId == usuarioId);
        }

        private async Task CargarListas(
            int? servicioSeleccionado = null,
            int? empleadoSeleccionado = null)
        {
            var servicios = await _context.Servicios
                .OrderBy(s => s.Nombre)
                .ToListAsync();

            var empleados = await _context.Empleados
                .OrderBy(e => e.NombreCompleto)
                .ToListAsync();

            ViewBag.ServicioId = new SelectList(
                servicios,
                "ServicioId",
                "Nombre",
                servicioSeleccionado);

            ViewBag.EmpleadoId = new SelectList(
                empleados,
                "EmpleadoId",
                "NombreCompleto",
                empleadoSeleccionado);
        }

    private void CargarHoras(TimeSpan? horaSeleccionada = null)
        {
            var horas = new List<SelectListItem>
            {
                new SelectListItem("09:00 a.m.", "09:00:00"),
                new SelectListItem("10:00 a.m.", "10:00:00"),
                new SelectListItem("11:00 a.m.", "11:00:00"),
                new SelectListItem("12:00 p.m.", "12:00:00"),
                new SelectListItem("01:00 p.m.", "13:00:00"),
                new SelectListItem("02:00 p.m.", "14:00:00"),
                new SelectListItem("03:00 p.m.", "15:00:00"),
                new SelectListItem("04:00 p.m.", "16:00:00"),
                new SelectListItem("05:00 p.m.", "17:00:00"),
                new SelectListItem("06:00 p.m.", "18:00:00")
            };

            if (horaSeleccionada.HasValue)
            {
                var hora = horas.FirstOrDefault(h =>
                    h.Value == horaSeleccionada.Value.ToString());

                if (hora != null)
                {
                    hora.Selected = true;
                }
            }

            ViewBag.HorasDisponibles = horas;
        }
    }
}
