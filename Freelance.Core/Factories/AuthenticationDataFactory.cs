using CSharpFunctionalExtensions;
using Freelance.Core.Abstraction;
using Freelance.Core.Models;

namespace Freelance.Core.Factories
{
    public class AuthenticationDataFactory : IAuthenticationDataFactory
    {
        public Result<AuthenticationData> Create(string login, string password)
        {
            if (string.IsNullOrWhiteSpace(login))
            {
                return Result.Failure<AuthenticationData>("Логин пустой");
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                return Result.Failure<AuthenticationData>("Пароль пустой");
            }

            return Result.Success<AuthenticationData>(new AuthenticationData(login, password));
        }
    }
}
