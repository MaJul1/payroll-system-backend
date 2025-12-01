using System;
using Microsoft.AspNetCore.Mvc.Filters;

namespace payroll_system_backend_webapi.Filters;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class PublicAuthorization : Attribute, IAuthorizationFilter
{
  private readonly IConfiguration configuration;

  public PublicAuthorization(IConfiguration configuration)
  {
    this.configuration = configuration;
  }

  public void OnAuthorization(AuthorizationFilterContext context)
  {
    string apiKeyHeaderName = "X-API-KEY";
    if (!context.HttpContext.Request.Headers.TryGetValue(apiKeyHeaderName, out var extractedApiKey))
    {
      context.HttpContext.Response.StatusCode = 401; // Unauthorized
      context.Result = new Microsoft.AspNetCore.Mvc.JsonResult(new { Message = "API Key was not provided." });
      return;
    }

    var apiKey = configuration.GetValue<string>("publicKey");
    if (!apiKey!.Equals(extractedApiKey))
    {
      context.HttpContext.Response.StatusCode = 401; // Unauthorized
      context.Result = new Microsoft.AspNetCore.Mvc.JsonResult(new { Message = "Unauthorized client." });
      return;
    }
  }
}
