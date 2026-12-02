namespace PetStock.API.IAM.Infrastructure.Tokens.Jwt.Configuration;

/// <summary>Settings of the JWT tokens, read from the "TokenSettings" section.</summary>
public class TokenSettings
{
    public required string Secret { get; set; }
}