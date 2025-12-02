using CSharpFunctionalExtensions;

namespace Freelance.Core.Models
{
    public class User
    {
        public Guid Id { get; private set; }

        public string? Name { get; private set; } = string.Empty;

        public string? Description { get; private set; } = string.Empty;

        public ClientFile? Resume { get; private set; }

        public ClientFile? Photo {  get; private set; }

        public string Login { get; private set; }

        public string Password { get; private set; }

        public User(Guid guid, string? name, string? description, ClientFile? resume, ClientFile? photo, string password, string login)
        {
            Id = guid;
            Name = name;
            Description = description;
            Resume = resume;
            Photo = photo;
            Password = password;
            Login = login;
        }

    }
}
