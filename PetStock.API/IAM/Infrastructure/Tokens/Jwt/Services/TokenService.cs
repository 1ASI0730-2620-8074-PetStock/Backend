using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using PetStock.API.IAM.Application.Internal.OutboundServices;
using PetStock.API.IAM.Domain.Model.Aggregates;
using PetStock.API.IAM.Infrastructure.Tokens.Jwt.Configuration;

namespace PetStock.API.IAM.Infrastructure.Tokens.Jwt.Services;

/// <summary>Generates and validates JWT access tokens.</summary>
public class TokenService(IOptions<TokenSettings> tokenSettings, ILogger<TokenService> logger) : ITokenService
{
    private readonly TokenSettings _tokenSettings = tokenSettings.Value;

    public string GenerateToken(User user, DateTime expiresAt)
    {
        var key = Encoding.UTF8.GetBytes(_tokenSettings.Secret);
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim("sid", user.Id.ToString())
            }),
            Expires = expiresAt,
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256)
        };

        var tokenHandler = new JsonWebTokenHandler();
        return tokenHandler.CreateToken(tokenDescriptor);
    }

    public async Task<int?> ValidateToken(string token)
    {
        if (string.IsNullOrWhiteSpace(token))
            return null;

        try
        {
            var tokenHandler = new JsonWebTokenHandler();
            var key = Encoding.UTF8.GetBytes(_tokenSettings.Secret);
            var tokenValidationResult = await tokenHandler.ValidateTokenAsync(token,
                new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidAlgorithms = new[] { SecurityAlgorithms.HmacSha256 },
                    RequireSignedTokens = true,
                    RequireExpirationTime = true,
                    ValidateLifetime = true,
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ClockSkew = TimeSpan.Zero
                });

            if (!tokenValidationResult.IsValid ||
                tokenValidationResult.SecurityToken is not JsonWebToken jwtToken)
                return null;

            var userId = jwtToken.Claims.FirstOrDefault(claim => claim.Type == "sid")?.Value;
            return int.TryParse(userId, out var id) && id > 0 ? id : null;
        }
        catch (Exception)
        {
            logger.LogWarning("JWT validation failed.");
            return null;
        }
    }
}