using System.ComponentModel.DataAnnotations;

namespace FL.PRACTIPAGO.Api.Models.Auth
{
    public class LoginRequest
    {       
        [Required]
        [StringLength(30)]
        public string str_Login { get; set; }

        [Required]
        [StringLength(30)]
        public string str_Password { get; set; }
    }
}
