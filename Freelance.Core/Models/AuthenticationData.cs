namespace Freelance.Core.Models
{
    public class AuthenticationData
    {
        public AuthenticationData(string login, string password)
        {
            Login = login;
            Password = password;
        }

        public string Login { get; private set; } = string.Empty;
        public string Password { get; private set; } = string.Empty;
    }
}
