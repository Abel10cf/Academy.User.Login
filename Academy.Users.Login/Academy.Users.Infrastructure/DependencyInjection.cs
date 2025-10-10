using Academy.Users.Infrastructure.InjectionManager;
using Microsoft.Extensions.DependencyInjection;

namespace Academy.Users.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureService(this IServiceCollection services)
    {

        RepositoriesManager.AddRepositories(services);

        return services; 
    }
}
