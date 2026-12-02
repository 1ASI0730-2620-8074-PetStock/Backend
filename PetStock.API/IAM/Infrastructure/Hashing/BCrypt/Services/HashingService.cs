using PetStock.API.IAM.Application.Internal.OutboundServices;
using BCryptNet = BCrypt.Net.BCrypt;

namespace PetStock.API.IAM.Infrastructure.Hashing.BCrypt.Services;

/// <summary>BCrypt implementation of the hashing service.</summary>
public class HashingService : IHashingService
{
    public string HashPassword(string password) =>
        BCryptNet.HashPassword(password);

    public bool VerifyPassword(string password, string passwordHash) =>
        BCryptNet.Verify(password, passwordHash);
}