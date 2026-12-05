using Microsoft.EntityFrameworkCore;
using SalonBelleza.Models;
using SalonBelleza.Services;

namespace SalonBelleza.Data
{
    public static class DbInicializador
    {
        public static void Inicializar(
            ApplicationDbContext context)
        {
            context.Database.Migrate();

            if (context.Usuarios.Any())
            {
                return;
            }

            var authService = new AuthService(context);

            authService.Registrar(
                "admin",
                "admin@salon.com",
                "Administrador del sistema",
                "Admin123!",
                Rol.Administrador);

            authService.Registrar(
                "recepcion",
                "recepcion@salon.com",
                "Personal de recepción",
                "Recep123!",
                Rol.Recepcion);

            authService.Registrar(
                "colaborador",
                "colaborador@salon.com",
                "Colaborador del salón",
                "Colab123!",
                Rol.Colaborador);

            authService.Registrar(
                "cliente",
                "cliente@salon.com",
                "Cliente de prueba",
                "Cliente123!",
                Rol.Cliente);
        }
    }
}