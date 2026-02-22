using FluentValidation;
using Pharmacy.Application.Auth.Commands;

namespace Pharmacy.Application.Auth.Validators;

public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    private static readonly string[] ReservedAdminDomains = ["@pharmacy.com"];

    public RegisterCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Invalid email format")
            .Must(email => !IsReservedAdminEmail(email))
            .WithMessage("Registration with this email domain is not allowed");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required")
            .MinimumLength(6).WithMessage("Password must be at least 6 characters");

        RuleFor(x => x.FullName)
            .MinimumLength(2).WithMessage("Full name must be at least 2 characters")
            .When(x => !string.IsNullOrEmpty(x.FullName));
    }

    private static bool IsReservedAdminEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email)) return false;
        return ReservedAdminDomains.Any(domain =>
            email.EndsWith(domain, StringComparison.OrdinalIgnoreCase));
    }
}
