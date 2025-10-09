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

        // Endpoint TEMPORAL para hashear contraseñas
        //customerGroup.MapPost("hash-passwords", HashPasswordsTemp);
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

        return Results.Ok(result.Value);
    }

    // Endpoint TEMPORAL para actualizar contraseas a hash
    private static async Task<IResult> HashPasswordsTemp(
        AppDbContext db,
        IPasswordHasher hasher)
    {
        foreach (var user in db.Users)
        {
            // Solo si la contrasea no est hasheada an
            if (!user.passwordHash.StartsWith("$2a$"))
            {
                user.passwordHash = hasher.HashPassword(user.passwordHash);
            }
        }

        await db.SaveChangesAsync();
        return Results.Ok("Contraseas hasheadas correctamente");
    }
}