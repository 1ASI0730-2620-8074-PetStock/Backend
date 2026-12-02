using PetStock.API.IAM.Domain.Model.Aggregates;

namespace PetStock.API.IAM.Application.Internal.OutboundServices;

/// <summary>Generates and validates the access tokens of the users.</summary>
public interface ITokenService
{
    string GenerateToken(User user, DateTime expiresAt);
    Task<int?> ValidateToken(string token);
}