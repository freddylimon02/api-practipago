using System.ComponentModel.DataAnnotations;

namespace FL.PRACTIPAGO.Api.Models.Auth
{
    public class LoginRequest
    {
        [Required(ErrorMessage = "El usuario es requerido")]
        [StringLength(30, MinimumLength = 3, ErrorMessage = "El usuario debe tener entre 3 y 30 caracteres")]
        public string str_Login { get; set; }

        [Required(ErrorMessage = "La contraseña es requerida")]
        [StringLength(30, MinimumLength = 3, ErrorMessage = "La contraseña debe tener entre 3 y 30 caracteres")]
        public string str_Password { get; set; }
    }
}
