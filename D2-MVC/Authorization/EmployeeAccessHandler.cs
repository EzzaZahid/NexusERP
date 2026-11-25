
using Microsoft.AspNetCore.Authorization;
using NexusERP_D2.Models;

namespace NexusERP_D2.Authorization
{
    public class EmployeeAccessHandler
        : AuthorizationHandler<EmployeeAccessRequirement, Employee>
    {
        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            EmployeeAccessRequirement requirement,
            Employee employee)
        {
            // Admin can access every employee record.
            if (context.User.IsInRole("Admin"))
            {
                context.Succeed(requirement);
                return Task.CompletedTask;
            }

            // An employee can access only their own record.
            string? loggedInUserId = context.User.FindFirst(
                System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (!string.IsNullOrEmpty(loggedInUserId) &&
                employee.ApplicationUserId == loggedInUserId)
            {
                context.Succeed(requirement);
            }

            return Task.CompletedTask;
        }
    }
}
