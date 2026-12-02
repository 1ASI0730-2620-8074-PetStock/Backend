using PetStock.API.IAM.Infrastructure.Pipeline.Middleware.Components;

namespace PetStock.API.IAM.Infrastructure.Pipeline.Middleware.Extensions;

/// <summary>
/// Registers the request authorization middleware.
/// </summary>
public static class RequestAuthorizationMiddlewareExtensions
{
    public static IApplicationBuilder UseRequestAuthorization(
        this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<RequestAuthorizationMiddleware>();
    }
}