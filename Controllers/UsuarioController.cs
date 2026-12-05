using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SalonBelleza.Data;
using SalonBelleza.Models;
using SalonBelleza.Services;
using SalonBelleza.Filtros;

namespace SalonBelleza.Controllers
{
    [RolAuthorize(Rol.Administrador)]
    public class UsuarioController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UsuarioController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Usuario
        public async Task<IActionResult> Index()
        {
            var usuarios = await _context.Usuarios
                .Include(u => u.Rol)
                .Include(u => u.Cliente)
                .ToListAsync();

            return View(usuarios);
        }

        // GET: Usuario/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var usuario = await _context.Usuarios
                .Include(u => u.Rol)
                .Include(u => u.Cliente)
                .FirstOrDefaultAsync(u => u.UsuarioId == id);

            if (usuario == null)
            {
                return NotFound();
            }

            return View(usuario);
        }

        // GET: Usuario/Create
        public async Task<IActionResult> Create()
        {
            await CargarRoles();
            await CargarClientes();

            return View(new Usuario
            {
                Activo = true
            });
        }

        // POST: Usuario/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("UsuarioId,NombreUsuario,Correo,NombreCompleto,RolId,Activo,ClienteId")]
            Usuario usuario,
            string password)
        {
            ModelState.Remove(nameof(Usuario.PasswordHash));
            ModelState.Remove(nameof(Usuario.PasswordSalt));

            usuario.NombreUsuario =
                usuario.NombreUsuario.Trim();

            usuario.Correo =
                usuario.Correo.Trim().ToLower();

            usuario.NombreCompleto =
                usuario.NombreCompleto.Trim();

            if (string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError(
                    "password",
                    "Debe ingresar una contraseña.");
            }
            else if (password.Length < 6)
            {
                ModelState.AddModelError(
                    "password",
                    "La contraseña debe tener al menos 6 caracteres.");
            }

            bool usuarioExiste = await _context.Usuarios
                .AnyAsync(u =>
                    u.NombreUsuario == usuario.NombreUsuario ||
                    u.Correo == usuario.Correo);

            if (usuarioExiste)
            {
                ModelState.AddModelError(
                    "",
                    "El usuario o correo ya están registrados.");
            }

            bool rolExiste = await _context.Roles
                .AnyAsync(r => r.RolId == usuario.RolId);

            if (!rolExiste)
            {
                ModelState.AddModelError(
                    "RolId",
                    "Debe seleccionar un rol válido.");
            }

            if (ModelState.IsValid)
            {
                var resultadoHash =
                    PasswordHasher.CrearHash(password);

                usuario.PasswordHash =
                    resultadoHash.Hash;

                usuario.PasswordSalt =
                    resultadoHash.Salt;

                usuario.FechaRegistro =
                    DateTime.Now;

                usuario.IntentosFallidos = 0;

                _context.Usuarios.Add(usuario);

                await _context.SaveChangesAsync();

                TempData["Mensaje"] =
                    "Usuario creado correctamente.";

                return RedirectToAction(nameof(Index));
            }

            await CargarRoles(usuario.RolId);
            await CargarClientes(usuario.ClienteId);

            return View(usuario);
        }

        // GET: Usuario/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var usuario = await _context.Usuarios
                .FindAsync(id);

            if (usuario == null)
            {
                return NotFound();
            }

            await CargarRoles(usuario.RolId);
            await CargarClientes(usuario.ClienteId);

            return View(usuario);
        }

        // POST: Usuario/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("UsuarioId,NombreUsuario,Correo,NombreCompleto,RolId,Activo,ClienteId")]
            Usuario usuario,
            string? password)
        {
            if (id != usuario.UsuarioId)
            {
                return NotFound();
            }

            ModelState.Remove(nameof(Usuario.PasswordHash));
            ModelState.Remove(nameof(Usuario.PasswordSalt));

            usuario.NombreUsuario =
                usuario.NombreUsuario.Trim();

            usuario.Correo =
                usuario.Correo.Trim().ToLower();

            usuario.NombreCompleto =
                usuario.NombreCompleto.Trim();

            bool usuarioExiste = await _context.Usuarios
                .AnyAsync(u =>
                    u.UsuarioId != usuario.UsuarioId &&
                    (u.NombreUsuario == usuario.NombreUsuario ||
                     u.Correo == usuario.Correo));

            if (usuarioExiste)
            {
                ModelState.AddModelError(
                    "",
                    "El usuario o correo ya están registrados.");
            }

            bool rolExiste = await _context.Roles
                .AnyAsync(r => r.RolId == usuario.RolId);

            if (!rolExiste)
            {
                ModelState.AddModelError(
                    "RolId",
                    "Debe seleccionar un rol válido.");
            }

            var usuarioActual = await _context.Usuarios
                .FindAsync(usuario.UsuarioId);

            if (usuarioActual == null)
            {
                return NotFound();
            }

            if (!string.IsNullOrWhiteSpace(password) &&
                password.Length < 6)
            {
                ModelState.AddModelError(
                    "password",
                    "La contraseña debe tener al menos 6 caracteres.");
            }

            if (ModelState.IsValid)
            {
                usuarioActual.NombreUsuario =
                    usuario.NombreUsuario;

                usuarioActual.Correo =
                    usuario.Correo;

                usuarioActual.NombreCompleto =
                    usuario.NombreCompleto;

                usuarioActual.RolId =
                    usuario.RolId;

                usuarioActual.ClienteId =
                    usuario.ClienteId;

                usuarioActual.Activo =
                    usuario.Activo;

                if (!string.IsNullOrWhiteSpace(password))
                {
                    var resultadoHash =
                        PasswordHasher.CrearHash(password);

                    usuarioActual.PasswordHash =
                        resultadoHash.Hash;

                    usuarioActual.PasswordSalt =
                        resultadoHash.Salt;
                }

                await _context.SaveChangesAsync();

                TempData["Mensaje"] =
                    "Usuario actualizado correctamente.";

                return RedirectToAction(nameof(Index));
            }

            await CargarRoles(usuario.RolId);
            await CargarClientes(usuario.ClienteId);

            return View(usuario);
        }

        // GET: Usuario/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var usuario = await _context.Usuarios
                .Include(u => u.Rol)
                .Include(u => u.Cliente)
                .FirstOrDefaultAsync(u =>
                    u.UsuarioId == id);

            if (usuario == null)
            {
                return NotFound();
            }

            return View(usuario);
        }

        // POST: Usuario/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var usuario = await _context.Usuarios
                .FindAsync(id);

            if (usuario == null)
            {
                return NotFound();
            }

            _context.Usuarios.Remove(usuario);

            await _context.SaveChangesAsync();

            TempData["Mensaje"] =
                "Usuario eliminado correctamente.";

            return RedirectToAction(nameof(Index));
        }

        private async Task CargarRoles(int? rolSeleccionado = null)
        {
            var roles = await _context.Roles
                .OrderBy(r => r.Nombre)
                .ToListAsync();

            ViewBag.RolId = new SelectList(
                roles,
                "RolId",
                "Nombre",
                rolSeleccionado);
        }

        private async Task CargarClientes(
            int? clienteSeleccionado = null)
        {
            var clientes = await _context.Clientes
                .OrderBy(c => c.NombreCompleto)
                .ToListAsync();

            ViewBag.ClienteId = new SelectList(
                clientes,
                "ClienteId",
                "NombreCompleto",
                clienteSeleccionado);
        }
    }
}