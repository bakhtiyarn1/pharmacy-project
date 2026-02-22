namespace Pharmacy.Application.Auth.DTOs;

public record AuthResult(string Token, Guid UserId, string Email);
