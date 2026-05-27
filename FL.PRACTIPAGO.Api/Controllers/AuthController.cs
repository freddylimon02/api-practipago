using FL.PRACTIPAGO.Api.Attributes;
using FL.PRACTIPAGO.Api.Models.Auth;
using FL.PRACTIPAGO.Api.services;
using Microsoft.AspNetCore.Mvc;

namespace FL.PRACTIPAGO.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _authService;
        private readonly ILogger<AuthController> _logger;

        public AuthController(AuthService authService, ILogger<AuthController> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        /// <summary>
        /// Autenticación de usuario - Obtener token JWT
        /// </summary>
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            // Validar modelo
            if (!ModelState.IsValid)
            {
                return BadRequest(new
                {
                    exito = false,
                    mensaje = "Datos de login inválidos",
                    errores = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)
                });
            }

            try
            {
                var result = await _authService.AuthenticateAsync(request);

                return Ok(new
                {
                    exito = true,
                    mensaje = "Autenticación exitosa",
                    data = result
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new
                {
                    exito = false,
                    mensaje = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en login para usuario: {Login}", request.str_Login);
                //return StatusCode(500, new
                //{
                //    exito = false,
                //    mensaje = "Error interno del servidor"
                //});
                //esta parte del codigo es para debugear
                return StatusCode(500, new
                {
                    exito = false,
                    mensaje = ex.Message,
                    detalle = ex.InnerException?.Message,
                    stackTrace = ex.StackTrace
                });
            }
        }

        /// <summary>
        /// Obtener información del usuario autenticado actualmente
        /// </summary>
        
        //[HttpGet("me")]
        //[Authorize]
        //public IActionResult GetCurrentUser()
        //{
        //    var userInfo = new
        //    {
        //        ID_SystemUser = HttpContext.Items["ID_SystemUser"],
        //        str_UsuarioFullName = HttpContext.Items["str_UsuarioFullName"],
        //        str_Login = HttpContext.Items["str_Login"],
        //        str_GA_Key = HttpContext.Items["str_GA_Key"],
        //        Permisos = HttpContext.Items["Permissions"]
        //    };

        //    return Ok(new
        //    {
        //        exito = true,
        //        mensaje = "Información del usuario obtenida",
        //        data = userInfo
        //    });
        //}

        /// <summary>
        /// Validar si el token actual es válido
        /// </summary>
        
        //[HttpGet("validate")]
        //[Authorize]
        //public IActionResult ValidateToken()
        //{
        //    return Ok(new
        //    {
        //        exito = true,
        //        mensaje = "Token válido",
        //        data = new
        //        {
        //            vigente = true,
        //            usuario = HttpContext.Items["str_Login"],
        //            expiracion = DateTime.UtcNow.AddHours(8) // Esto deberías calcularlo desde el token
        //        }
        //    });
        //}

        /// <summary>
        /// Cerrar sesión (invalida token localmente - el cliente debe eliminar el token)
        /// </summary>
        
        [HttpPost("logout")]
        [Authorize]
        public IActionResult Logout()
        {
            var userId = HttpContext.Items["ID_SystemUser"];
            var userName = HttpContext.Items["str_Login"];

            _logger.LogInformation("Usuario {UserName} (ID: {UserId}) cerró sesión", userName, userId);

            return Ok(new
            {
                exito = true,
                mensaje = "Sesión cerrada exitosamente"
            });
        }
    }
}
