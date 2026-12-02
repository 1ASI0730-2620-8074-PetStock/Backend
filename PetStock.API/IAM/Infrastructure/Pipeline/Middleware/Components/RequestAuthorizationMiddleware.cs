using System.Net.Http.Headers;
using PetStock.API.IAM.Application.Internal.OutboundServices;
using PetStock.API.IAM.Application.Services;
using PetStock.API.IAM.Domain.Model.Queries;
using PetStock.API.IAM.Infrastructure.Pipeline.Middleware.Attributes;

namespace PetStock.API.IAM.Infrastructure.Pipeline.Middleware.Components;

/// <summary>Validates access tokens and sets the authenticated user in the request context.</summary>
public class RequestAuthorizationMiddleware(
    RequestDelegate next,
    ILogger<RequestAuthorizationMiddleware> logger)
{
    public async Task InvokeAsync(
        HttpContext context,
        IUserQueryService userQueryService,
        ITokenService tokenService)
    {
        var allowAnonymous = context.GetEndpoint()?.Metadata
            .GetMetadata<AllowAnonymousAttribute>() is not null;

        if (allowAnonymous)
        {
            await next(context);
            return;
        }

        var authorization = context.Request.Headers["Authorization"].FirstOrDefault();

        if (AuthenticationHeaderValue.TryParse(authorization, out var header) &&
            string.Equals(header.Scheme, "Bearer", StringComparison.OrdinalIgnoreCase) &&
            !string.IsNullOrWhiteSpace(header.Parameter))
        {
            var userId = await tokenService.ValidateToken(header.Parameter);

            if (userId.HasValue)
            {
                var query = new GetUserByIdQuery(userId.Value);
                var user = await userQueryService.Handle(query, context.RequestAborted);

                if (user is not null)
                {
                    context.Items["User"] = user;
                    logger.LogDebug("Authenticated user {UserId}", userId.Value);
                }
            }
        }

        await next(context);
    }
}