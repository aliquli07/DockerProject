using System.Diagnostics;
using System.Security.Claims;
using System.Text.Json;
using System.Text.Json.Nodes;
using FreelanceAze_Backend.Application.DTOs.Audit;
using FreelanceAze_Backend.Application.Interfaces.Services.Audit;
using FreelanceAze_Backend.Application.Common.Responses;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace FreelanceAze_Backend.Api.Filters;

public class AuditTrailActionFilter : IAsyncActionFilter
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = false
    };

    private static readonly HashSet<string> SensitiveKeys = new(StringComparer.OrdinalIgnoreCase)
    {
        "password",
        "confirmPassword",
        "currentPassword",
        "newPassword",
        "token",
        "refreshToken",
        "accessToken",
        "code",
        "data"
    };

    private readonly IAuditLogService _auditLogService;

    public AuditTrailActionFilter(IAuditLogService auditLogService)
    {
        _auditLogService = auditLogService;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var startedAt = DateTime.UtcNow;
        var stopwatch = Stopwatch.StartNew();
        var executedContext = await next();
        stopwatch.Stop();

        var httpContext = context.HttpContext;
        var auditAttribute = context.ActionDescriptor.EndpointMetadata
            .OfType<AuditTrailAttribute>()
            .LastOrDefault();

        var statusCode = ResolveStatusCode(executedContext);
        var isSuccessful = statusCode is >= 200 and < 400;
        var responseMessage = TryExtractResponseMessage(executedContext.Result);
        var errorMessage = executedContext.Exception?.GetBaseException().Message;

        var auditRequest = new CreateAuditLogRequestDto
        {
            UserId = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier),
            ActorType = ResolveActorType(httpContext.User),
            ActorName = httpContext.User.FindFirst("fullName")?.Value
                        ?? httpContext.User.FindFirstValue(ClaimTypes.Name)
                        ?? "Anonim istifadəçi",
            ActorEmail = httpContext.User.FindFirstValue(ClaimTypes.Email),
            ActorRoles = ResolveRoles(httpContext.User),
            Category = auditAttribute?.Category ?? ResolveFallbackCategory(httpContext.Request.Path.Value),
            ActionName = auditAttribute?.ActionName ?? $"{httpContext.Request.Method} {httpContext.Request.Path.Value}",
            MessageAz = ResolveMessage(auditAttribute, isSuccessful, responseMessage, errorMessage),
            DetailsJson = BuildDetailsJson(context, auditAttribute, responseMessage, errorMessage, stopwatch.ElapsedMilliseconds),
            HttpMethod = httpContext.Request.Method,
            Path = httpContext.Request.Path.Value,
            QueryString = httpContext.Request.QueryString.HasValue ? httpContext.Request.QueryString.Value : null,
            IpAddress = httpContext.Connection.RemoteIpAddress?.ToString(),
            UserAgent = httpContext.Request.Headers.UserAgent.ToString(),
            TraceId = httpContext.TraceIdentifier,
            Source = "HTTP",
            StatusCode = statusCode,
            IsSuccessful = isSuccessful,
            OccurredAt = startedAt
        };

        try
        {
            await _auditLogService.LogAsync(auditRequest, httpContext.RequestAborted);
            httpContext.Items["AuditTrailLogged"] = true;
        }
        catch
        {
            // Audit log xətası əsas request axınını dayandırmamalıdır.
        }
    }

    private static int ResolveStatusCode(ActionExecutedContext context)
    {
        if (context.Exception is not null && !context.ExceptionHandled)
            return StatusCodes.Status500InternalServerError;

        return context.Result switch
        {
            UnauthorizedResult => StatusCodes.Status401Unauthorized,
            UnauthorizedObjectResult => StatusCodes.Status401Unauthorized,
            ForbidResult => StatusCodes.Status403Forbidden,
            NotFoundResult => StatusCodes.Status404NotFound,
            NotFoundObjectResult => StatusCodes.Status404NotFound,
            ObjectResult objectResult => objectResult.StatusCode ?? context.HttpContext.Response.StatusCode,
            StatusCodeResult statusCodeResult => statusCodeResult.StatusCode,
            FileResult => StatusCodes.Status200OK,
            EmptyResult => context.HttpContext.Response.StatusCode == 0 ? StatusCodes.Status200OK : context.HttpContext.Response.StatusCode,
            _ => context.HttpContext.Response.StatusCode == 0 ? StatusCodes.Status200OK : context.HttpContext.Response.StatusCode
        };
    }

    private static string ResolveMessage(
        AuditTrailAttribute? attribute,
        bool isSuccessful,
        string? responseMessage,
        string? errorMessage)
    {
        if (attribute is null)
        {
            if (isSuccessful)
                return "API sorğusu uğurla tamamlandı.";

            return string.IsNullOrWhiteSpace(errorMessage)
                ? "API sorğusu uğursuz oldu."
                : $"API sorğusu uğursuz oldu. Səbəb: {errorMessage}";
        }

        if (isSuccessful)
            return attribute.SuccessMessage;

        if (!string.IsNullOrWhiteSpace(attribute.FailureMessage))
            return attribute.FailureMessage;

        if (!string.IsNullOrWhiteSpace(responseMessage))
            return $"{attribute.ActionName} zamanı xəta baş verdi. Səbəb: {responseMessage}";

        if (!string.IsNullOrWhiteSpace(errorMessage))
            return $"{attribute.ActionName} zamanı xəta baş verdi. Səbəb: {errorMessage}";

        return $"{attribute.ActionName} zamanı xəta baş verdi.";
    }

    private static string BuildDetailsJson(
        ActionExecutingContext context,
        AuditTrailAttribute? attribute,
        string? responseMessage,
        string? errorMessage,
        long elapsedMilliseconds)
    {
        var details = new Dictionary<string, object?>
        {
            ["kontroller"] = context.ActionDescriptor.RouteValues.TryGetValue("controller", out var controller) ? controller : null,
            ["action"] = context.ActionDescriptor.RouteValues.TryGetValue("action", out var action) ? action : null,
            ["muddetMs"] = elapsedMilliseconds,
            ["routeParametrlari"] = context.RouteData.Values
                .Where(item => !string.Equals(item.Key, "controller", StringComparison.OrdinalIgnoreCase)
                            && !string.Equals(item.Key, "action", StringComparison.OrdinalIgnoreCase))
                .ToDictionary(item => item.Key, item => SanitizeSimpleValue(item.Key, item.Value)),
            ["sorguParametrlari"] = context.HttpContext.Request.Query
                .ToDictionary(item => item.Key, item => SanitizeSimpleValue(item.Key, item.Value.ToString()))
        };

        if (attribute?.IncludeRequestData != false)
        {
            details["emeliyyatGirisi"] = context.ActionArguments
                .ToDictionary(item => item.Key, item => SanitizeComplexValue(item.Key, item.Value));
        }

        if (!string.IsNullOrWhiteSpace(responseMessage))
            details["apiMesaji"] = responseMessage;

        if (!string.IsNullOrWhiteSpace(errorMessage))
            details["xeta"] = errorMessage;

        return JsonSerializer.Serialize(details, JsonOptions);
    }

    private static object? SanitizeSimpleValue(string key, object? value)
    {
        return IsSensitiveKey(key) ? "***gizledildi***" : value?.ToString();
    }

    private static object? SanitizeComplexValue(string key, object? value)
    {
        if (value is null)
            return null;

        if (IsSensitiveKey(key))
            return "***gizledildi***";

        if (value is IFormFile file)
        {
            return new
            {
                ad = file.FileName,
                olcuBayt = file.Length,
                nov = file.ContentType
            };
        }

        if (value is IEnumerable<IFormFile> files)
        {
            return files.Select(file => new
            {
                ad = file.FileName,
                olcuBayt = file.Length,
                nov = file.ContentType
            }).ToList();
        }

        if (value is string
            || value is Guid
            || value is Guid?
            || value is DateTime
            || value is DateTime?
            || value is DateTimeOffset
            || value is DateTimeOffset?
            || value is Enum
            || value.GetType().IsPrimitive
            || value is decimal
            || value is decimal?)
        {
            return value;
        }

        try
        {
            var node = JsonSerializer.SerializeToNode(value, value.GetType(), JsonOptions);
            return SanitizeNode(node);
        }
        catch
        {
            return value.ToString();
        }
    }

    private static object? SanitizeNode(JsonNode? node, string? currentKey = null)
    {
        if (node is null)
            return null;

        if (IsSensitiveKey(currentKey))
            return "***gizledildi***";

        return node switch
        {
            JsonObject jsonObject => jsonObject.ToDictionary(
                item => item.Key,
                item => SanitizeNode(item.Value, item.Key)),
            JsonArray jsonArray => jsonArray.Select(item => SanitizeNode(item)).ToList(),
            JsonValue jsonValue => jsonValue.ToJsonString().Trim('"'),
            _ => node.ToJsonString()
        };
    }

    private static bool IsSensitiveKey(string? key)
    {
        return !string.IsNullOrWhiteSpace(key) && SensitiveKeys.Contains(key);
    }

    private static string ResolveActorType(ClaimsPrincipal user)
    {
        if (user?.Identity?.IsAuthenticated != true)
            return "Anonim";

        if (user.IsInRole("Admin"))
            return "Admin";

        return "İstifadəçi";
    }

    private static string? ResolveRoles(ClaimsPrincipal user)
    {
        var roles = user.FindAll(ClaimTypes.Role)
            .Select(claim => claim.Value)
            .Where(role => !string.IsNullOrWhiteSpace(role))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        return roles.Count == 0 ? null : string.Join(", ", roles);
    }

    private static string ResolveFallbackCategory(string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return "Sistem";

        if (path.Contains("/api/auth", StringComparison.OrdinalIgnoreCase))
            return "Autentifikasiya";

        if (path.Contains("/api/admin", StringComparison.OrdinalIgnoreCase))
            return "Admin";

        if (path.Contains("/api/profile", StringComparison.OrdinalIgnoreCase))
            return "Profil";

        if (path.Contains("/api/workspace", StringComparison.OrdinalIgnoreCase))
            return "Workspace";

        return "API";
    }

    private static string? TryExtractResponseMessage(IActionResult? result)
    {
        if (result is not ObjectResult objectResult || objectResult.Value is null)
            return null;

        return objectResult.Value switch
        {
            ApiResponse<string> stringResponse => stringResponse.Message,
            _ => objectResult.Value.GetType().GetProperty("Message")?.GetValue(objectResult.Value)?.ToString()
        };
    }
}
