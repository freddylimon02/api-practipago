using FL.PRACTIPAGO.Api.Data;
using FL.PRACTIPAGO.Api.Models.Auth;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace FL.PRACTIPAGO.Api.services
{
    public class AuthService
    {
        private readonly IConfiguration _configuration;
        private readonly ApplicationDbContext _context;
        private readonly ILogger<AuthService> _logger;
        
        public AuthService(IConfiguration configuration, ApplicationDbContext context, ILogger<AuthService> logger)
        {
            _configuration = configuration;
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Autentica un usuario usando el SP existente proc___LoginDeUsuario
        /// </summary>
        public async Task<LoginResponse> AuthenticateAsync(LoginRequest request)
        {
            try
            {
                // Llamar al procedimiento almacenado existente
                var parameters = new[]
                {
                    new SqlParameter("@str_Login", request.str_Login),
                    new SqlParameter("@str_Password", request.str_Password)
                };

                //var usuario = await _context.Set<LoginResult>()
                //    .FromSqlRaw("EXEC [dbo].[proc___LoginDeUsuario] @str_Login, @str_Password", parameters)
                //    .FirstOrDefaultAsync();

                var usuario = (await _context.Set<LoginResult>()
                    .FromSqlRaw(
                        "EXEC [dbo].[proc___LoginDeUsuario] @str_Login, @str_Password",
                        parameters)
                    .ToListAsync())
                    .FirstOrDefault();
                if (usuario == null)
                {
                    _logger.LogWarning("Intento de login fallido para usuario: {Login}", request.str_Login);
                    throw new UnauthorizedAccessException("Usuario o contraseña incorrectos");
                }

                // Generar token JWT
                var token = GenerarToken(usuario, request.str_Login);

                // Registrar acceso exitoso (opcional - puedes crear este SP si lo necesitas)
                await RegistrarAccesoExitoso(usuario.ID_SystemUser);

                return new LoginResponse
                {
                    Token = token,
                    Expiracion = DateTime.UtcNow.AddHours(_configuration.GetValue<int>("Jwt:ExpirationHours")),
                    ID_SystemUser = usuario.ID_SystemUser,
                    str_UsuarioFullName = usuario.str_UsuarioFullName,
                    str_GA_Key = usuario.str_GA_Key ?? string.Empty,
                    str_Login = request.str_Login
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error en autenticación para usuario: {Login}", request.str_Login);
                throw;
            }
        }

       
        /// <summary>
        /// Genera el token JWT con la información del usuario
        /// </summary>
        private string GenerarToken(LoginResult usuario, string login)
        {
            var jwtSettings = _configuration.GetSection("Jwt");
            var key = Encoding.ASCII.GetBytes(jwtSettings["Key"]);

            var claims = new List<Claim>
            {
                new Claim("ID_SystemUser", usuario.ID_SystemUser.ToString()),
                new Claim("str_UsuarioFullName", usuario.str_UsuarioFullName),
                //new Claim("str_Login", usuario.str_Login ?? string.Empty),
                new Claim("str_Login", login ?? string.Empty),
                //new Claim("str_Login", request.str_Login ?? string.Empty),
                new Claim("str_GA_Key", usuario.str_GA_Key ?? string.Empty),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Iat, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString())
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.AddHours(jwtSettings.GetValue<int>("ExpirationHours")),
                Issuer = jwtSettings["Issuer"],
                Audience = jwtSettings["Audience"],
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }

        /// <summary>
        /// Registra el acceso exitoso en bitácora (opcional)
        /// </summary>
        private async Task RegistrarAccesoExitoso(int idSystemUser)
        {
            try
            {
                // Si tienes un SP para registrar accesos, puedes llamarlo aquí
                // var parameters = new[]
                // {
                //     new SqlParameter("@ID_SystemUser", idSystemUser),
                //     new SqlParameter("@dtm_FechaAcceso", DateTime.Now),
                //     new SqlParameter("@str_IPAddress", ObtenerIpAddress())
                // };
                // await _context.Database.ExecuteSqlRawAsync("EXEC [dbo].[proc_RegistrarAcceso] @ID_SystemUser, @dtm_FechaAcceso, @str_IPAddress", parameters);

                _logger.LogInformation("Acceso exitoso para usuario ID: {UserId}", idSystemUser);
            }
            catch (Exception ex)
            {
                // No permitir que el log falle la autenticación
                _logger.LogWarning(ex, "Error al registrar acceso");
            }
        }

        /// <summary>
        /// Valida un token JWT y devuelve la información del usuario
        /// </summary>
        public ClaimsPrincipal ValidarToken(string token)
        {
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Key"]);

                var validationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = true,
                    ValidIssuer = _configuration["Jwt:Issuer"],
                    ValidateAudience = true,
                    ValidAudience = _configuration["Jwt:Audience"],
                    ClockSkew = TimeSpan.Zero
                };

                var principal = tokenHandler.ValidateToken(token, validationParameters, out _);
                return principal;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Obtiene información del usuario desde el token
        /// </summary>
        public UserInfo GetUserInfoFromToken(string token)
        {
            var principal = ValidarToken(token);
            if (principal == null)
                return null;

            return new UserInfo
            {
                ID_SystemUser = int.Parse(principal.Claims.First(x => x.Type == "ID_SystemUser").Value),
                str_UsuarioFullName = principal.Claims.First(x => x.Type == "str_UsuarioFullName").Value,
                str_Login = principal.Claims.First(x => x.Type == "str_Login").Value,
                str_GA_Key = principal.Claims.First(x => x.Type == "str_GA_Key").Value,
                Permisos = principal.Claims.Where(x => x.Type == "Permiso").Select(x => x.Value).ToList()
            };
        }
    }

    // Clase para mapear el resultado del SP
    public class LoginResult
    {
        public int ID_SystemUser { get; set; }
        public string str_UsuarioFullName { get; set; }
        public string str_GA_Key { get; set; }
        //public string str_Login { get; set; }
    }
}
