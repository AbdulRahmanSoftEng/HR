using System.Security.Claims;

namespace HRSystemApi.Authorization
{
    public static class CustomClaimTypes
    {
        public const string EmployeeId = "EmployeeId";
        public const string UserId = ClaimTypes.NameIdentifier; // alias للوضوح
    }
}