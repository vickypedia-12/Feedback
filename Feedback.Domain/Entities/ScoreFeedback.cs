using Feedback.Domain.Enums;

namespace Feedback.Domain.Entities;

public sealed class ScoreFeedback
{
    public required string Username { get; init; }

    public required int Score { get; init; }

    public required ScoreAgreement Agreement { get; init; }

    public required IReadOnlyCollection<string> DisagreementReasons { get; init; }

    public required string Reason { get; init; }

    public required DateTime SubmittedAtUtc { get; init; }
}