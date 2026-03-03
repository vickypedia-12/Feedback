using Feedback.Application.Interfaces;

namespace Feedback.Application.Services;

public sealed class AssessmentService(IAssessmentRepository assessmentRepository) : IAssessmentService
{
    public async Task<int?> GetScoreAsync(string username, CancellationToken cancellationToken = default)
    {
        var assessment = await assessmentRepository.GetByUsernameAsync(username, cancellationToken);
        return assessment?.Score;
    }
}