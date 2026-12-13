namespace HRMSystem.Authorization
{
    using Microsoft.AspNetCore.Authorization;
    using System.Security.Claims;

    // This authorization handler enforces the ownership rule for User resources.
    // It checks whether the current user is either:
    // - An Admin (full access), OR
    // - The owner of the User record being requested
    public class UserOwnerOrAdminHandler
        : AuthorizationHandler<UserOwnerOrAdminRequirement, int>
    {
        protected override Task HandleRequirementAsync(
            AuthorizationHandlerContext context,
            UserOwnerOrAdminRequirement requirement,
            int userId  )
        {
            // Admin override
            if (context.User.IsInRole("Super Admin"))
            {
                context.Succeed(requirement);
                return Task.CompletedTask;
            }

            // Ownership check
            var id= context.User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (int.TryParse(id, out int authenticatedUserId) &&
                authenticatedUserId == userId)
            {
                context.Succeed(requirement);
            }

            return Task.CompletedTask;
        }
    }
}
