using Microsoft.EntityFrameworkCore;
using SalonBelleza.Data;
using SalonBelleza.Models;

namespace SalonBelleza.Services
{
    public record ResultadoOperacion(
        bool Exito,
        string Mensaje,
        Usuario? Usuario = null);

    public class AuthService
    {
        private const int MaxIntentos = 3;

        private readonly ApplicationDbContext _context;

        public AuthService(ApplicationDbContext context)
        {
            _context = context;
        }

        public ResultadoOperacion Registrar(
            string nombreUsuario,
            string correo,
            string nombreCompleto,
            string password,
            int rolId)
        {
            nombreUsuario = nombreUsuario.Trim();
            correo = correo.Trim().ToLower();
            nombreCompleto = nombreCompleto.Trim();

            if (string.IsNullOrWhiteSpace(nombreUsuario) ||
                string.IsNullOrWhiteSpace(correo) ||
                string.IsNullOrWhiteSpace(nombreCompleto) ||
                string.IsNullOrWhiteSpace(password))
            {
                return new(
                    false,
                    "Todos los campos son obligatorios.");
            }

            if (!correo.Contains("@"))
            {
                return new(
                    false,
                    "El correo no es válido.");
            }

            if (password.Length < 6)
            {
                return new(
                    false,
                    "La contraseña debe tener al menos 6 caracteres.");
            }

            bool existe = _context.Usuarios.Any(u =>
                u.NombreUsuario == nombreUsuario ||
                u.Correo == correo);

            if (existe)
            {
                return new(
                    false,
                    "El nombre de usuario o correo ya están registrados.");
            }

            var rol = _context.Roles
                .FirstOrDefault(r => r.RolId == rolId);

            if (rol == null)
            {
                return new(
                    false,
                    "El rol seleccionado no existe.");
            }

            var resultadoHash =
                PasswordHasher.CrearHash(password);

            var usuario = new Usuario
            {
                NombreUsuario = nombreUsuario,
                Correo = correo,
                NombreCompleto = nombreCompleto,
                PasswordHash = resultadoHash.Hash,
                PasswordSalt = resultadoHash.Salt,
                RolId = rolId,
                Activo = true,
                IntentosFallidos = 0,
                FechaRegistro = DateTime.Now
            };

            _context.Usuarios.Add(usuario);
            _context.SaveChanges();

            return new(
                true,
                "Usuario registrado correctamente.",
                usuario);
        }

        public ResultadoOperacion IniciarSesion(
            string usuarioOCorreo,
            string password)
        {
            string entrada = usuarioOCorreo.Trim();
            string correo = entrada.ToLower();

            var usuario = _context.Usuarios
                .Include(u => u.Rol)
                .FirstOrDefault(u =>
                    u.NombreUsuario == entrada ||
                    u.Correo == correo);

            if (usuario == null)
            {
                RegistrarAcceso(
                    null,
                    entrada,
                    false,
                    "Usuario inexistente");

                return new(
                    false,
                    "Usuario o contraseña incorrectos.");
            }

            if (!usuario.Activo)
            {
                RegistrarAcceso(
                    usuario.UsuarioId,
                    entrada,
                    false,
                    "Cuenta bloqueada");

                return new(
                    false,
                    "La cuenta está bloqueada.");
            }

            bool passwordCorrecta =
                PasswordHasher.Verificar(
                    password,
                    usuario.PasswordHash,
                    usuario.PasswordSalt);

            if (!passwordCorrecta)
            {
                usuario.IntentosFallidos++;

                if (usuario.IntentosFallidos >= MaxIntentos)
                {
                    usuario.Activo = false;

                    RegistrarAcceso(
                        usuario.UsuarioId,
                        entrada,
                        false,
                        "Cuenta bloqueada por intentos fallidos");

                    return new(
                        false,
                        "La cuenta fue bloqueada por exceso de intentos.");
                }

                RegistrarAcceso(
                    usuario.UsuarioId,
                    entrada,
                    false,
                    "Contraseña incorrecta");

                int restantes =
                    MaxIntentos - usuario.IntentosFallidos;

                return new(
                    false,
                    $"Contraseña incorrecta. Intentos restantes: {restantes}.");
            }

            usuario.IntentosFallidos = 0;
            usuario.UltimoAcceso = DateTime.Now;

            RegistrarAcceso(
                usuario.UsuarioId,
                entrada,
                true,
                "Inicio de sesión correcto");

            return new(
                true,
                $"Bienvenido(a), {usuario.NombreCompleto}.",
                usuario);
        }

        private void RegistrarAcceso(
            int? usuarioId,
            string nombreIntentado,
            bool exitoso,
            string detalle)
        {
            var historial = new HistorialAcceso
            {
                UsuarioId = usuarioId,
                NombreUsuarioIntentado =
                    nombreIntentado.Length > 100
                    ? nombreIntentado[..100]
                    : nombreIntentado,
                Exitoso = exitoso,
                Detalle = detalle,
                Fecha = DateTime.Now
            };

            _context.HistorialAccesos.Add(historial);
            _context.SaveChanges();
        }
    }
}