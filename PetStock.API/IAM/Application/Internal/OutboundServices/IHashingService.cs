namespace PetStock.API.IAM.Application.Internal.OutboundServices;

/// <summary>Hashes and verifies user passwords.</summary>
public interface IHashingService
{
    string HashPassword(string password);
    bool VerifyPassword(string password, string passwordHash);
}