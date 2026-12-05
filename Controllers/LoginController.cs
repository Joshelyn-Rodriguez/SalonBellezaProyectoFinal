using Microsoft.AspNetCore.Mvc;
using SalonBelleza.Models;
using SalonBelleza.Services;
using SalonBelleza.Filtros;

namespace SalonBelleza.Controllers
{
    public class LoginController : Controller
    {
        public IActionResult AccesoDenegado()
        {
            return View();
        }
        private readonly AuthService _authService;

        public LoginController(AuthService authService)
        {
            _authService = authService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(LoginViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                return View(modelo);
            }

            var resultado = _authService.IniciarSesion(
                modelo.UsuarioOCorreo,
                modelo.Password);

            if (!resultado.Exito ||
                resultado.Usuario == null)
            {
                ModelState.AddModelError(
                    "",
                    resultado.Mensaje);

                return View(modelo);
            }

            var usuario = resultado.Usuario;

            HttpContext.Session.SetInt32(
                "UsuarioId",
                usuario.UsuarioId);

            HttpContext.Session.SetInt32(
                "RolId",
                usuario.RolId);

            HttpContext.Session.SetString(
                "NombreUsuario",
                usuario.NombreUsuario);

            HttpContext.Session.SetString(
                "NombreCompleto",
                usuario.NombreCompleto);

            HttpContext.Session.SetString(
                "NombreRol",
                usuario.Rol?.Nombre ?? "");

            return RedirectToAction(
                "Index",
                "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction(nameof(Index));
        }
    }
}