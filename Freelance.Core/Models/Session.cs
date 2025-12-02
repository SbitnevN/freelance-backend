namespace Freelance.Core.Models
{
    public class Session
    {
        public Guid Id { get; set; }

        public Guid UserID { get; set; }

        public Session(Guid id, Guid userId)
        {
            Id = id;
            UserID = userId;
        }
    }
}
