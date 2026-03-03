using Feedback.Application.Interfaces;

namespace Feedback.Application.Services;

public sealed class AuthService(IUserRepository userRepository) : IAuthService
{
    public async Task<bool> ValidateCredentialsAsync(string username, string password, CancellationToken cancellationToken = default)
    {
        var user = await userRepository.GetByUsernameAsync(username, cancellationToken);
        if (user is null)
        {
            return false;
        }

        return string.Equals(user.Password, password, StringComparison.Ordinal);
    }
}