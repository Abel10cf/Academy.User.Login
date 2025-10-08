using Academy.Users.Application.Users.Commands.UserLogin;
using Academy.Users.Domain.Services.PasswordHashes;
using Academy.Users.Infrastructure.Persistence.Context;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace Academy.Users.Presentation.Modules;

public static class UsersModule
{
    private const string BASE_URL = "api/v1/user/";
    public static void AddUsersModules(this IEndpointRouteBuilder app)
    {
        var customerGroup = app.MapGroup(BASE_URL);

        customerGroup.MapPost("login", CreateCustomer);
    }

    // EndPoint para el post
    private static async Task<IResult> CreateCustomer(
       [FromBody] LoginUserCommandRequest request,
       ISender sender,
       CancellationToken cancellationToken)
    {
        var command = new LoginUSerCommand(request);
        var result = await sender.Send(command, cancellationToken);

        if (result.Value == null)
            return Results.Content("Usuario bloqueado o inactivo");

        return Results.Created($"{BASE_URL}{result.Value.UserId}", result.Value);
    }

    // Endpoint TEMPORAL para actualizar contraseñas a hash
    private static async Task<IResult> HashPasswordsTemp(
        AppDbContext db,
        IPasswordHasher hasher)
    {
        foreach (var user in db.Users)
        {
            // Solo si la contraseña no está hasheada aún
            if (!user.PasswordHash.StartsWith("$2a$"))
            {
                user.PasswordHash = hasher.HashPassword(user.PasswordHash);
            }
        }

        await db.SaveChangesAsync();
        return Results.Ok("Contraseñas hasheadas correctamente");
    }
}