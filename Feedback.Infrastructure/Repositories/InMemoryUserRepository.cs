using Feedback.Application.Interfaces;
using Feedback.Domain.Entities;

namespace Feedback.Infrastructure.Repositories;

public sealed class InMemoryUserRepository : IUserRepository
{
    private static readonly List<User> Users =
    [
        new User { Username = "demo", Password = "password123" }
    ];

    public Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default)
    {
        var user = Users.FirstOrDefault(u => string.Equals(u.Username, username, StringComparison.OrdinalIgnoreCase));
        return Task.FromResult(user);
    }
}