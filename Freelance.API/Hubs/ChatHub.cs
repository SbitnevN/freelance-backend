using Freelance.API.Contracts;
using Freelance.Core.Abstraction;
using Freelance.Core.Models;
using Freelance.Core.Utils;
using Freelance.DataAccess;
using Freelance.DataAccess.Entities;
using Microsoft.AspNetCore.SignalR;

public class ChatHub : Hub
{
    private readonly FreelanceDatabaseContext _context;
    private readonly IUserRepository _userRepository;

    public ChatHub(FreelanceDatabaseContext context, IUserRepository userRepository)
    {
        _context = context;
        _userRepository = userRepository;
    }

    public async Task SendMessage(Guid userId, string text)
    {
        MessageEntity message = new MessageEntity
        {
            Text = text,
            Time = DateTime.UtcNow,
            UserId = userId
        };

        _context.Messages.Add(message);
        await _context.SaveChangesAsync();

        User? user = await _userRepository.GetById(userId);
        if (user == null)
            throw new Exception("User not found");

        UserResponse response = new UserResponse(
            user.Id, user.Name, user.Description,
            ClientFileTool.Upload(user.Resume?.Path, "resume"),
            ClientFileTool.Upload(user.Photo?.Path, "photo"),
            user.Login);

        await Clients.All.SendAsync("ReceiveMessage", response, message.Text, message.Time);
    }
}
