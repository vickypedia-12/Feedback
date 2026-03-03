using Feedback.Application.Interfaces;
using Feedback.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Feedback.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IAssessmentService, AssessmentService>();
        services.AddScoped<IFeedbackService, FeedbackService>();

        return services;
    }
}