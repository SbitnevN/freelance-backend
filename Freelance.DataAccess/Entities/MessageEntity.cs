namespace Freelance.DataAccess.Entities;

public class MessageEntity
{
    public Guid Id { get; set; }

    public string Text { get; set; } = string.Empty;

    public DateTime Time { get; set; }

    public Guid UserId { get; set; }

    public UserEntity? User { get; set; }
}
