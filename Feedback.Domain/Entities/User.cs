namespace Feedback.Domain.Entities;

public sealed class User
{
    public required string Username { get; init; }

    public required string Password { get; init; }
}