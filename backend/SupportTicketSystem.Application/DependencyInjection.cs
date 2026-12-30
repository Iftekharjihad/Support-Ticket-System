using Microsoft.Extensions.DependencyInjection;

namespace SupportTicketSystem.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Application services will be registered here.
        return services;
    }
}