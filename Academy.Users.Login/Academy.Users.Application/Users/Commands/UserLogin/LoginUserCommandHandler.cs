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

        // 400 - Missing required data
        if (req == null || string.IsNullOrWhiteSpace(req.Email) || string.IsNullOrWhiteSpace(req.Password))
        {
            throw new InvalidRequestDataException("Faltan datos en la petición");
        }

        // Search for user
        User user = await _userRepository.GetByEmailAsync(req.Email);

        // 401 - Invalid credentials or user does not exist
        if (user == null || !_passwordHasher.VerifyPassword(req.Password, user.PasswordHash))
        {
            throw new InvalidCredentialsException("Credenciales inválidas");
        }

        // 403 - User blocked or inactive
        if (!string.Equals(user.Status, "ACTIVE", StringComparison.OrdinalIgnoreCase))
        {
            throw new UnauthorizedAccessException("Usuario bloqueado o inactivo");
        }

        // 200 - OK 
        LoginUserCommandResponse response = new LoginUserCommandResponse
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
