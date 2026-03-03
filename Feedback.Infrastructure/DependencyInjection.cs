using Feedback.Application.Interfaces;
using Feedback.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Feedback.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IUserRepository, InMemoryUserRepository>();
        services.AddSingleton<IAssessmentRepository, InMemoryAssessmentRepository>();
        services.AddSingleton<IFeedbackRepository, InMemoryFeedbackRepository>();

        return services;
    }
}