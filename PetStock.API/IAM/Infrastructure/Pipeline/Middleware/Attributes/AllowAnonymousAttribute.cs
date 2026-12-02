namespace PetStock.API.IAM.Infrastructure.Pipeline.Middleware.Attributes;

/// <summary>
/// Allows an action to be accessed without authentication.
/// </summary>
[AttributeUsage(AttributeTargets.Method)]
public class AllowAnonymousAttribute : Attribute
{
}