using HelpDesk.Api.Security;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace HelpDesk.Api.Swagger;

/// <summary>Marca con candado las operaciones de escritura, que exigen el header X-User.</summary>
public class UserHeaderOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        if (HttpMethods.IsGet(context.ApiDescription.HttpMethod ?? HttpMethods.Get))
            return;

        var scheme = new OpenApiSecurityScheme
        {
            Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = HeaderCurrentUser.HeaderName }
        };
        operation.Security.Add(new OpenApiSecurityRequirement { [scheme] = [] });
    }
}
