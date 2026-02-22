using MediatR;
using Pharmacy.Application.Auth.DTOs;

namespace Pharmacy.Application.Auth.Commands;

public record RegisterCommand(
    string Email,
    string Password,
    string? FullName
) : IRequest<AuthResult>;
