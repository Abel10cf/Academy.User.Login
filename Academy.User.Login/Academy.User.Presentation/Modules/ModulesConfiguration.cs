using Microsoft.AspNetCore.Builder;

namespace Academy.User.Presentation.Modules;

public static class ModulesConfiguration
{
    public static void Configure(WebApplication app)
    {
        app.AddUsersModules();
    }
}
