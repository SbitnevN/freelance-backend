using CSharpFunctionalExtensions;
using Freelance.Core.Models;

namespace Freelance.Core.Abstraction
{
    public interface IUserFactory
    {
        Result<User> Create(Guid guid, string? name, string? description, ClientFile? resume, ClientFile? photo, string password, string login);
    }
}