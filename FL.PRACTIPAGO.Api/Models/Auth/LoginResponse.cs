namespace FL.PRACTIPAGO.Api.Models.Auth
{
    public class LoginResponse
    {
        
        public string Token { get; set; }
        public DateTime Expiracion { get; set; }
        public int ID_SystemUser { get; set; }
        public string str_UsuarioFullName { get; set; }
        public string str_GA_Key { get; set; }
        public List<PermisoUsuario> Permisos { get; set; }
    }
}
