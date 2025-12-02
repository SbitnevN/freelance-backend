using CSharpFunctionalExtensions;
using Freelance.Core.Models;

namespace Freelance.Core.Abstraction
{
    public interface IAuthenticationDataFactory
    {
        Result<AuthenticationData> Create(string login, string password);
    }
}