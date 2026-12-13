namespace HRMSystem.Authorization
{
    using HRSystemApi.Authorization;
    using Microsoft.AspNetCore.Authorization;
    using System.Security.Claims;

    // This authorization handler enforces the ownership rule for Employee resources.
    // It checks whether the current user is either:
    // - An Admin (full access), OR
    // - The owner of the Employee record being requested
    public class EmployeeOwnerOrAdminHandler
        : AuthorizationHandler<EmployeeOwnerOrAdminRequirement, int>
    {

        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            EmployeeOwnerOrAdminRequirement requirement,
            int employeeId)
        {
            // Admin override
            if (context.User.IsInRole("Super Admin"))
            {
                context.Succeed(requirement);
                return Task.CompletedTask;
            }

            // Ownership check
            var empId = context.User.FindFirstValue(CustomClaimTypes.EmployeeId);

            if (int.TryParse(empId, out int authenticatedEmployeeId) &&
                authenticatedEmployeeId == employeeId)
            {
                context.Succeed(requirement);
            }

            return Task.CompletedTask;
        }
    }
}
