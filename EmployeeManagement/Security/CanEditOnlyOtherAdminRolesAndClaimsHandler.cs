using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Claims;

namespace EmployeeManagement.Security
{
    public class CanEditOnlyOtherAdminRolesAndClaimsHandler
        : AuthorizationHandler<ManageAdminRolesAndClaimsRequirement>
    {
        protected override async Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            ManageAdminRolesAndClaimsRequirement requirement)
        {
            HttpContext httpContext = context.Resource switch
            {
                HttpContext http => http,
                AuthorizationFilterContext filter => filter.HttpContext,
                _ => null
            };

            if (httpContext == null)
                return;

            string loggedInAdminId = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            string adminIdBeingEdited = httpContext.Request.Query["userId"];

            if (string.IsNullOrEmpty(adminIdBeingEdited))
                adminIdBeingEdited = httpContext.Request.RouteValues["userId"]?.ToString();

            if (context.User.IsInRole("Admin") &&
                context.User.HasClaim("Edit Role", "True") &&
                !string.IsNullOrEmpty(loggedInAdminId) &&
                !string.IsNullOrEmpty(adminIdBeingEdited) &&
                !string.Equals(adminIdBeingEdited, loggedInAdminId, StringComparison.OrdinalIgnoreCase))
            {
                context.Succeed(requirement);
            }

            await Task.CompletedTask;
        }
    }
}