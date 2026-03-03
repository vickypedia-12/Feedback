namespace Feedback.Application.Interfaces;

public interface IAssessmentService
{
    Task<int?> GetScoreAsync(string username, CancellationToken cancellationToken = default);
}