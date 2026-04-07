using System.Security.Cryptography;
using System.Text;
using FreelanceAze_Backend.Application.Common.Responses;
using FreelanceAze_Backend.Infrastructure.Settings;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Options;

namespace FreelanceAze_Backend.Api.Filters;

public sealed class InternalServiceTokenFilter : IAsyncActionFilter
{
    private readonly OrderDocumentWorkerSettings _settings;

    public InternalServiceTokenFilter(IOptions<OrderDocumentWorkerSettings> options)
    {
        _settings = options.Value;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var expectedToken = _settings.InternalToken ?? string.Empty;
        var providedToken = context.HttpContext.Request.Headers[OrderDocumentWorkerSettings.HeaderName].ToString();

        if (!IsTokenMatch(expectedToken, providedToken))
        {
            context.Result = new UnauthorizedObjectResult(ApiResponse<string>.Fail("Unauthorized"));
            return;
        }

        await next();
    }

    private static bool IsTokenMatch(string expectedToken, string providedToken)
    {
        if (string.IsNullOrWhiteSpace(expectedToken) || string.IsNullOrWhiteSpace(providedToken))
        {
            return false;
        }

        var expectedBytes = Encoding.UTF8.GetBytes(expectedToken);
        var providedBytes = Encoding.UTF8.GetBytes(providedToken);
        return CryptographicOperations.FixedTimeEquals(expectedBytes, providedBytes);
    }
}
