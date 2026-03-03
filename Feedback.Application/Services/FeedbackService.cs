using Feedback.Application.Interfaces;
using Feedback.Domain.Entities;
using Feedback.Domain.Enums;

namespace Feedback.Application.Services;

public sealed class FeedbackService(IFeedbackRepository feedbackRepository) : IFeedbackService
{
    public async Task SubmitAsync(
        string username,
        int score,
        ScoreAgreement agreement,
        IReadOnlyCollection<string> disagreementReasons,
        string reason,
        CancellationToken cancellationToken = default)
    {
        var feedback = new ScoreFeedback
        {
            Username = username,
            Score = score,
            Agreement = agreement,
            DisagreementReasons = disagreementReasons,
            Reason = reason,
            SubmittedAtUtc = DateTime.UtcNow
        };

        await feedbackRepository.SaveAsync(feedback, cancellationToken);
    }
}