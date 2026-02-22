using MediatR;
using Pharmacy.Application.Auth.Commands;
using Pharmacy.Application.Auth.DTOs;
using Pharmacy.Application.Interfaces;

namespace Pharmacy.Application.Auth.Handlers;

public class RegisterHandler(IIdentityService identityService) : IRequestHandler<RegisterCommand, AuthResult>
{
    public Task<AuthResult> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        return identityService.RegisterAsync(request.Email, request.Password, request.FullName, cancellationToken);
    }
}
