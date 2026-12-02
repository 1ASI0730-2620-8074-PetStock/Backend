using PetStock.API.IAM.Domain.Model.Aggregates;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace PetStock.API.IAM.Infrastructure.Pipeline.Middleware.Attributes;

/// <summary>
/// Requires an authenticated user to access a protected endpoint.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class AuthorizeAttribute : Attribute, IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var allowAnonymous = context.ActionDescriptor.EndpointMetadata
            .OfType<AllowAnonymousAttribute>().Any();

        if (allowAnonymous)
            return;

        var user = context.HttpContext.Items["User"] as User;

        if (user is null)
            context.Result = new UnauthorizedResult();
    }
}