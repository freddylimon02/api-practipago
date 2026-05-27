using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace FL.PRACTIPAGO.Api.Middleware
{
    public class JwtMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IConfiguration _configuration;
        private readonly ILogger<JwtMiddleware> _logger;
        public JwtMiddleware(RequestDelegate next, IConfiguration configuration, ILogger<JwtMiddleware> logger)
        {
            _next = next;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            // Obtener el token del header Authorization
            var token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();

            if (token != null)
            {
                AttachUserToContext(context, token);
            }

            await _next(context);
        }

        private void AttachUserToContext(HttpContext context, string token)
        {
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"]);

                tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = true,
                    ValidIssuer = _configuration["Jwt:Issuer"],
                    ValidateAudience = true,
                    ValidAudience = _configuration["Jwt:Audience"],
                    ClockSkew = TimeSpan.Zero
                }, out SecurityToken validatedToken);

                var jwtToken = (JwtSecurityToken)validatedToken;

                // Extraer información del usuario del token y guardarla en el contexto
                var userId = jwtToken.Claims.First(x => x.Type == "ID_SystemUser").Value;
                var userFullName = jwtToken.Claims.First(x => x.Type == "str_UsuarioFullName").Value;
                var userLogin = jwtToken.Claims.First(x => x.Type == "str_Login").Value;
                var gaKey = jwtToken.Claims.First(x => x.Type == "str_GA_Key").Value;

                context.Items["ID_SystemUser"] = int.Parse(userId);
                context.Items["str_UsuarioFullName"] = userFullName;
                context.Items["str_Login"] = userLogin;
                context.Items["str_GA_Key"] = gaKey;
                context.Items["Permissions"] = jwtToken.Claims
                    .Where(x => x.Type == "Permiso")
                    .Select(x => x.Value)
                    .ToList();
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error al validar token JWT");
            }
        }
    }
}
