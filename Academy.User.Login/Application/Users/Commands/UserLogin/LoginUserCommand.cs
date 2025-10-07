using Academy.User.Domain.Shared;
using MediatR;

namespace Academy.User.Application.Users.Commands.UserLogin;

public sealed record LoginUSerCommand(LoginUserCommandRequest request) : IRequest<Result<LoginUserCommandResponse>>;

