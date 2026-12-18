using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace PayregApi;

/// <summary>Shows a file picker in Swagger UI for the upload endpoint, which reads the file from the request.</summary>
public class UploadFileOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        if (context.ApiDescription.RelativePath?.Equals("timeattendance/upload", StringComparison.OrdinalIgnoreCase) != true) return;

        operation.RequestBody = new OpenApiRequestBody
        {
            Required = true,
            Content =
            {
                ["multipart/form-data"] = new OpenApiMediaType
                {
                    Schema = new OpenApiSchema
                    {
                        Type = "object",
                        Required = new HashSet<string> { "file" },
                        Properties = { ["file"] = new OpenApiSchema { Type = "string", Format = "binary" } }
                    }
                }
            }
        };
    }
}
