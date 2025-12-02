using CSharpFunctionalExtensions;
using Freelance.Core.Abstraction;
using Freelance.Core.Models;
using Freelance.Core.Сonstants;

namespace Freelance.Core.Factories
{
    public class UserFactory : IUserFactory
    {
        public Result<User> Create(Guid guid, string? name, string? description, ClientFile? resume,
                                          ClientFile? photo, string password, string login)
        {
            if (name?.Replace(" ", "") == string.Empty || name?.Length > UserConstants.MAX_NAME_LENGHT)
            {
                return Result.Failure<User>($"Имя не должно быть пустым и длина должна быть менее {UserConstants.MAX_NAME_LENGHT} символов");
            }

            if (description != null && description.Length > UserConstants.MAX_Description_LENGHT)
            {
                return Result.Failure<User>($"Описание не должно быть более {UserConstants.MAX_Description_LENGHT} символов");
            }

            if (string.IsNullOrEmpty(password))
            {
                return Result.Failure<User>($"Пароль не должен быть пустым");
            }

            if (login.Length > UserConstants.MAX_NAME_LENGHT)
            {
                return Result.Failure<User>($"Логин не должно быть пустым и длина должна быть менее {UserConstants.MAX_NAME_LENGHT} символов");
            }

            return Result.Success<User>(new User(guid, name, description, resume, photo, password, login));
        }
    }
}
