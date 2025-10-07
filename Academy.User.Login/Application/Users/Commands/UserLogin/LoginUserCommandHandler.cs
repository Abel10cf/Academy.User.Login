using Academy.User.Domain.Shared;
using MediatR;

namespace Academy.User.Application.Users.Commands.UserLogin;

public class LoginUserCommandHandler : IRequestHandler<LoginUSerCommand, Result<LoginUserCommandResponse>>
{
    public Task<Result<LoginUserCommandResponse>> Handle(LoginUSerCommand request, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
