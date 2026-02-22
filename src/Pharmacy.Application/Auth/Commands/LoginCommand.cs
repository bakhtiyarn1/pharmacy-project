using MediatR;
using Pharmacy.Application.Auth.DTOs;

namespace Pharmacy.Application.Auth.Commands;

public record LoginCommand(
    string Email,
    string Password
) : IRequest<AuthResult>;
