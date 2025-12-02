namespace Freelance.API.Contracts;

public record MessageResponse(UserResponse? Author, DateTime Time, string Text);
