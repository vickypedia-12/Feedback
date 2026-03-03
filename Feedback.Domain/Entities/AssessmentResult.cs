namespace Feedback.Domain.Entities;

public sealed class AssessmentResult
{
    public required string Username { get; init; }

    public required int Score { get; init; }
}