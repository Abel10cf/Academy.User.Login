using Academy.Users.Application.Services.JwtServices;
using Academy.Users.Domain.Entities.UserEntity.Models;
using Academy.Users.Domain.Entities.UserEntity.Repositories;
using Academy.Users.Domain.Exceptions;
using Academy.Users.Domain.Services.PasswordHashes;
using Academy.Users.Domain.Shared;
using MediatR;

namespace Academy.Users.Application.Users.Commands.UserLogin;

public class LoginUserCommandHandler : IRequestHandler<LoginUserCommand, Result<LoginUserCommandResponse>>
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

    public async Task<Result<LoginUserCommandResponse>> Handle(LoginUserCommand request, CancellationToken cancellationToken)
    {
        LoginUserCommandRequest req = request.request;

        // 400 - Faltan datos
        if (req == null || string.IsNullOrWhiteSpace(req.email) || string.IsNullOrWhiteSpace(req.password))
        {
            throw new InvalidRequestDataException("Faltan datos en la petición");
        }

        // Buscar usuario
        User user = await _userRepository.GetByEmailAsync(req.email);

        // 401 - Credenciales inválidas o usuario no existe
        if (user == null || !_passwordHasher.VerifyPassword(req.password, user.passwordHash))
        {
            throw new InvalidCredentialsException("Credenciales inválidas");
        }

        // 403 - Usuario bloqueado o inactivo
        if (!string.Equals(user.status, "ACTIVE", StringComparison.OrdinalIgnoreCase))
        {
            throw new UnauthorizedAccessException("Usuario bloqueado o inactivo");
        }

        // 200 - OK 
        LoginUserCommandResponse response = new LoginUserCommandResponse
        {
            userId = user.userId,
            firstName = user.firstName,
            lastName = user.lastName,
            email = user.email,
            token = _jwtService.GenerateToken(user.email, user.userId),
            message = "Autenticación exitosa",
            httpStatus = 200
        };

        return Result<LoginUserCommandResponse>.Success(response, "200");
    }
}
