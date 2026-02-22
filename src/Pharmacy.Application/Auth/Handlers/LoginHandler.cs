using MediatR;
using Pharmacy.Application.Auth.Commands;
using Pharmacy.Application.Auth.DTOs;
using Pharmacy.Application.Interfaces;

namespace Pharmacy.Application.Auth.Handlers;

public class LoginHandler(IIdentityService identityService) : IRequestHandler<LoginCommand, AuthResult>
{
    public Task<AuthResult> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        return identityService.LoginAsync(request.Email, request.Password, cancellationToken);
    }
}
