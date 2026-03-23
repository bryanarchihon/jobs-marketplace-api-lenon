using JobMarketPlace.API.Authentication;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace JobMarketPlace.API.Swagger
{
    public class ApiKeyOperationFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            var hasRoleAuth =
                context.MethodInfo.DeclaringType?
                    .GetCustomAttributes(typeof(RoleAuthorizeAttribute), true).Length > 0
                || context.MethodInfo
                    .GetCustomAttributes(typeof(RoleAuthorizeAttribute), true).Length > 0;

            if (!hasRoleAuth)
                return;

            operation.Security = new List<OpenApiSecurityRequirement>
        {
            new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "X-Api-Key"
                        }
                    },
                    Array.Empty<string>()
                }
            }
        };
        }
    }
}
