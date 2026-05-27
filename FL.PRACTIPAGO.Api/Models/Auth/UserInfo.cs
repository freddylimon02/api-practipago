namespace FL.PRACTIPAGO.Api.Models.Auth
{
    public class UserInfo
    {
        public int ID_SystemUser { get; set; }
        public string str_UsuarioFullName { get; set; }
        public string str_Login { get; set; }
        public string str_GA_Key { get; set; }
        public List<string> Permisos { get; set; }
    }
}
