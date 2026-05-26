namespace FL.PRACTIPAGO.Api.Models.Auth
{
    public class UserSessionInfo
    {
        public int ID_SystemUser { get; set; }
        public string str_UsuarioFullName { get; set; }
        public string str_Login { get; set; }
        public string str_GA_Key { get; set; }
        public DateTime LoginTime { get; set; }
    }
}
