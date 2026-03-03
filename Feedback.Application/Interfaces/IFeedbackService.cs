using Feedback.Domain.Enums;

namespace Feedback.Application.Interfaces;

public interface IFeedbackService
{
    Task SubmitAsync(
        string username,
        int score,
        ScoreAgreement agreement,
        IReadOnlyCollection<string> disagreementReasons,
        string reason,
        CancellationToken cancellationToken = default);
}