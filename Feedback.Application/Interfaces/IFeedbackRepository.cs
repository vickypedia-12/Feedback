using Feedback.Domain.Entities;

namespace Feedback.Application.Interfaces;

public interface IFeedbackRepository
{
    Task SaveAsync(ScoreFeedback feedback, CancellationToken cancellationToken = default);
}