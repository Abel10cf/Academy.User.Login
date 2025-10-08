using Academy.Users.Application.Services.JwtServices;
﻿using Academy.Users.Domain.Entities.UserEntity.Repositories;
using Academy.Users.Domain.Exceptions;
using Academy.Users.Domain.Services.PasswordHashes;
using Academy.Users.Domain.Shared;
using MediatR;

namespace Academy.Users.Application.Users.Commands.UserLogin;

public class LoginUserCommandHandler : IRequestHandler<LoginUSerCommand, Result<LoginUserCommandResponse>>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtService _jwtService;

    public LoginUserCommandHandler(IUserRepository userRepository, IPasswordHasher passwordHasher, IJwtService jwtService)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _jwtService = jwtService;
    }

    public async Task<Result<LoginUserCommandResponse>> Handle(LoginUSerCommand request, CancellationToken cancellationToken)
    {
        var req = request.request;

        // 400 - Faltan datos
        if (req == null || string.IsNullOrWhiteSpace(req.email) || string.IsNullOrWhiteSpace(req.password))
        {
            throw new InvalidRequestDataException("Faltan datos en la petición");
        }

        // Buscar usuario
        var user = await _userRepository.GetByEmailAsync(req.email);

        // 401 - Credenciales inválidas (usando hash)
        if (user == null || !_passwordHasher.VerifyPassword(req.password, user.PasswordHash))
        {
            throw new InvalidCredentialsException("Credenciales inválidas");
        }

        // 403 - Usuario bloqueado o inactivo
        if (!string.Equals(user.Status, "ACTIVE", StringComparison.OrdinalIgnoreCase))
        {
            throw new UnauthorizedAccessException("Usuario bloqueado o inactivo");
        }

        // 200 - OK (token por ahora vacío)
        var response = new LoginUserCommandResponse
        {
            UserId = user.UserId,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            Token = _jwtService.GenerateToken(user.Email, user.UserId),
            Message = "Autenticación exitosa",
            HttpStatus = 200
        };

        return Result<LoginUserCommandResponse>.Success(response, "200");
    }
}
