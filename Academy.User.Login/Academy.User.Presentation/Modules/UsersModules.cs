using Academy.User.Application.Users.Commands.UserLogin;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Academy.User.Presentation.Modules;

public static class UsersModules
{

    private const string BASE_URL = "api/v1/user/";

    public static void AddUsersModules(this IEndpointRouteBuilder app)
    {
        var userGroup = app.MapGroup(BASE_URL);

        // POST para crear usuario
        userGroup.MapPost("login", CreateCustomer);

      
    }

    private static async Task<IResult> CreateCustomer(
        [FromBody] LoginUserCommandRequest request,
        ISender sender,
        CancellationToken cancellationToken)
    {
        var command = new LoginUSerCommand(request);
        var result = await sender.Send(command, cancellationToken);

        if (result.Value == null)
            return Results.Content("Unable to create user");

        return Results.Created($"{BASE_URL}{result.Value.UserId}", result.Value);
    }

}
