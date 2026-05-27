using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace FL.PRACTIPAGO.Api.Attributes
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class AuthorizeAttribute : Attribute, IAuthorizationFilter
    {
        private readonly string[] _permisos;

        public AuthorizeAttribute(params string[] permisos)
        {
            _permisos = permisos;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            // Verificar si el endpoint permite anónimo
            var allowAnonymous = context.ActionDescriptor.EndpointMetadata
                .Any(em => em.GetType() == typeof(AllowAnonymousAttribute));

            if (allowAnonymous)
                return;

            // Verificar si el usuario está autenticado
            var userId = context.HttpContext.Items["ID_SystemUser"]?.ToString();
            if (string.IsNullOrEmpty(userId))
            {
                context.Result = new UnauthorizedObjectResult(new { mensaje = "No autorizado. Token inválido o ausente." });
                return;
            }

            // Verificar permisos específicos si se especificaron
            if (_permisos != null && _permisos.Any())
            {
                var userPermissions = context.HttpContext.Items["Permissions"] as List<string> ?? new List<string>();

                var hasPermission = _permisos.Any(requiredPermission =>
                    userPermissions.Any(up => up.Equals(requiredPermission, StringComparison.OrdinalIgnoreCase)));

                if (!hasPermission)
                {
                    context.Result = new ObjectResult(new { mensaje = "No tiene permisos suficientes para realizar esta acción" })
                    {
                        StatusCode = 403
                    };
                    return;
                }
            }
        }
    }
}
