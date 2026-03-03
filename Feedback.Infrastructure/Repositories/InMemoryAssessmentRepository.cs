using Feedback.Application.Interfaces;
using Feedback.Domain.Entities;

namespace Feedback.Infrastructure.Repositories;

public sealed class InMemoryAssessmentRepository : IAssessmentRepository
{
    private static readonly List<AssessmentResult> Assessments =
    [
        new AssessmentResult { Username = "demo", Score = 82 }
    ];

    public Task<AssessmentResult?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default)
    {
        var result = Assessments.FirstOrDefault(a => string.Equals(a.Username, username, StringComparison.OrdinalIgnoreCase));
        return Task.FromResult(result);
    }
}