using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace SalonBelleza.Filtros
{
    public class RolAuthorizeAttribute : ActionFilterAttribute
    {
        private readonly int[] _rolesPermitidos;

        public RolAuthorizeAttribute(params int[] rolesPermitidos)
        {
            _rolesPermitidos = rolesPermitidos;
        }

        public override void OnActionExecuting(
            ActionExecutingContext context)
        {
            int? usuarioId =
                context.HttpContext.Session.GetInt32("UsuarioId");

            if (!usuarioId.HasValue)
            {
                context.Result = new RedirectToActionResult(
                    "Index",
                    "Login",
                    null);

                return;
            }

            int? rolId =
                context.HttpContext.Session.GetInt32("RolId");

            bool tienePermiso =
                rolId.HasValue &&
                (
                    _rolesPermitidos.Length == 0 ||
                    _rolesPermitidos.Contains(rolId.Value)
                );

            if (!tienePermiso)
            {
                context.Result = new RedirectToActionResult(
                    "AccesoDenegado",
                    "Login",
                    null);
            }
        }
    }
}