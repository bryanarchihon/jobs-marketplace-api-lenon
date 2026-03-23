using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Claims;

namespace JobMarketPlace.API.Authentication
{
    public class RoleAuthorizeAttribute : Attribute, IAuthorizationFilter
    {
        private readonly RoleEnum[] _roles;

        public RoleAuthorizeAttribute(params RoleEnum[] roles)
        {
            _roles = roles;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var user = context.HttpContext.User;

            if (user.Identity is null || !user.Identity.IsAuthenticated)
            {
                context.Result = new JsonResult(new { error = "Authentication required." })
                {
                    StatusCode = StatusCodes.Status401Unauthorized
                };
                return;
            }

            if (_roles.Length == 0)
                return; // No specific role required — any authenticated user is allowed

            var roleClaim = user.FindFirst(ClaimTypes.Role)?.Value;
            if (roleClaim is null || !Enum.TryParse<RoleEnum>(roleClaim, out var userRole))
            {
                context.Result = new JsonResult(new { error = "Access denied. Insufficient permissions." })
                {
                    StatusCode = StatusCodes.Status403Forbidden
                };
                return;
            }

            if (!_roles.Contains(userRole))
            {
                context.Result = new JsonResult(new { error = "Access denied. Insufficient permissions." })
                {
                    StatusCode = StatusCodes.Status403Forbidden
                };
            }
        }
    }
}
