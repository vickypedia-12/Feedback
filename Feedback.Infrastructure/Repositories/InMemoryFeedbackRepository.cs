using Feedback.Application.Interfaces;
using Feedback.Domain.Entities;

namespace Feedback.Infrastructure.Repositories;

public sealed class InMemoryFeedbackRepository : IFeedbackRepository
{
    private static readonly List<ScoreFeedback> FeedbackItems = [];

    public Task SaveAsync(ScoreFeedback feedback, CancellationToken cancellationToken = default)
    {
        FeedbackItems.Add(feedback);
        return Task.CompletedTask;
    }
}