using Freelance.API.Contracts;
using Freelance.Core.Abstraction;
using Freelance.Core.Models;
using Freelance.Core.Utils;
using Freelance.DataAccess;
using Freelance.DataAccess.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Freelance.API.Controllers;

[ApiController]
[Route("[controller]")]
public class MessageController : ControllerBase
{
    private FreelanceDatabaseContext _context;
    private readonly IUserRepository _userRepository;

    public MessageController(FreelanceDatabaseContext context, IUserRepository userRepository)
    {
        _context = context;
        _userRepository = userRepository;
    }

    [HttpGet("/messages")]
    public async Task<ActionResult> GetMessages()
    {
        IEnumerable<MessageEntity> messages = await _context.Messages
            .AsNoTracking()
            .ToListAsync();

        return Ok(messages.Select(i => new MessageResponse(GetUserResponse(i.UserId).ConfigureAwait(false).GetAwaiter().GetResult(), i.Time, i.Text)));
    }

    private async Task<UserResponse> GetUserResponse(Guid userId)
    {
        User? user = await _userRepository.GetById(userId);
        if (user == null)
            throw new Exception("HowNo");

        return new UserResponse(
            user.Id, user.Name, user.Description,
            ClientFileTool.Upload(user.Resume?.Path, "resume"),
            ClientFileTool.Upload(user.Photo?.Path, "photo"),
            user.Login);
    }
}
