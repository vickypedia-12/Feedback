using Feedback.Domain.Entities;

namespace Feedback.Application.Interfaces;

public interface IAssessmentRepository
{
    Task<AssessmentResult?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default);
}