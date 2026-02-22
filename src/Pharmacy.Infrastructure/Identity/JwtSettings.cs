namespace Pharmacy.Infrastructure.Identity;

public class JwtSettings
{
    public const string SectionName = "JwtSettings";

    public required string SecretKey { get; init; }
    public required string Issuer { get; init; }
    public required string Audience { get; init; }
    public int ExpiryMinutes { get; init; } = 60;
}
