namespace Feedback.Application.Interfaces;

public interface IAuthService
{
    Task<bool> ValidateCredentialsAsync(string username, string password, CancellationToken cancellationToken = default);
}