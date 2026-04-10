using System.Text;

namespace FreelanceAze_Backend.Infrastructure.Configuration;

public static class EnvironmentBootstrapper
{
    private static readonly IReadOnlyDictionary<string, string[]> Aliases = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
    {
        ["SQLSERVER_CONNECTION_STRING"] = ["ConnectionStrings__SqlServer"],
        ["JWT_ISSUER"] = ["JwtSettings__Issuer"],
        ["JWT_AUDIENCE"] = ["JwtSettings__Audience"],
        ["JWT_SECRET_KEY"] = ["JwtSettings__SecretKey"],
        ["FRONTEND_BASE_URL"] = ["AppUrlSettings__FrontendBaseUrl"],
        ["EMAIL_HOST"] = ["EmailSettings__Host"],
        ["EMAIL_PORT"] = ["EmailSettings__Port"],
        ["EMAIL_USERNAME"] = ["EmailSettings__UserName"],
        ["EMAIL_PASSWORD"] = ["EmailSettings__Password"],
        ["EMAIL_FROM_EMAIL"] = ["EmailSettings__FromEmail"],
        ["EMAIL_FROM_NAME"] = ["EmailSettings__FromName"],
        ["EMAIL_ENABLE_SSL"] = ["EmailSettings__EnableSsl"],
        ["RABBITMQ_ENABLED"] = ["RabbitMqSettings__Enabled"],
        ["RABBITMQ_HOST"] = ["RabbitMqSettings__Host"],
        ["RABBITMQ_PORT"] = ["RabbitMqSettings__Port"],
        ["RABBITMQ_USERNAME"] = ["RabbitMqSettings__UserName"],
        ["RABBITMQ_PASSWORD"] = ["RabbitMqSettings__Password"],
        ["RABBITMQ_VHOST"] = ["RabbitMqSettings__VirtualHost"],
        ["RABBITMQ_EXCHANGE"] = ["RabbitMqSettings__ExchangeName"],
        ["RABBITMQ_ORDER_DOCUMENT_QUEUE"] = ["RabbitMqSettings__OrderDocumentQueueName"],
        ["RABBITMQ_ORDER_DOCUMENT_ROUTING_KEY"] = ["RabbitMqSettings__OrderDocumentRoutingKey"],
        ["PAYMENT_PROVIDER_NAME"] = ["PaymentGatewaySettings__ProviderName"],
        ["PAYMENT_SANDBOX_AUTO_APPROVE"] = ["PaymentGatewaySettings__SandboxAutoApprove"],
        ["PAYMENT_PENDING_LAST4"] = ["PaymentGatewaySettings__PendingCardLast4"],
        ["PAYMENT_FAILURE_LAST4"] = ["PaymentGatewaySettings__FailureCardLast4"],
        ["PAYMENT_WEBHOOK_SECRET"] = ["PaymentGatewaySettings__WebhookSecret"],
        ["PDF_WORKER_API_BASE_URL"] = ["OrderDocumentWorkerSettings__ApiBaseUrl"],
        ["PDF_WORKER_INTERNAL_TOKEN"] = ["OrderDocumentWorkerSettings__InternalToken"],
        ["PDF_WORKER_HTTP_TIMEOUT_SECONDS"] = ["OrderDocumentWorkerSettings__HttpTimeoutSeconds"]
    };

    public static void LoadDotEnv(string? startDirectory = null)
    {
        var envPath = FindEnvFile(startDirectory ?? Directory.GetCurrentDirectory());
        if (envPath is null || !File.Exists(envPath))
        {
            return;
        }

        foreach (var rawLine in File.ReadAllLines(envPath, Encoding.UTF8))
        {
            var line = rawLine.Trim();
            if (string.IsNullOrWhiteSpace(line) || line.StartsWith('#'))
            {
                continue;
            }

            var separatorIndex = line.IndexOf('=');
            if (separatorIndex <= 0)
            {
                continue;
            }

            var key = line[..separatorIndex].Trim();
            var value = StripQuotes(line[(separatorIndex + 1)..].Trim());
            SetIfMissing(key, value);

            if (!Aliases.TryGetValue(key, out var aliases))
            {
                continue;
            }

            foreach (var alias in aliases)
            {
                SetIfMissing(alias, value);
            }
        }
    }

    private static void SetIfMissing(string key, string value)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(key)))
        {
            Environment.SetEnvironmentVariable(key, value);
        }
    }

    private static string StripQuotes(string value)
    {
        if (value.Length >= 2 &&
            ((value.StartsWith('"') && value.EndsWith('"')) ||
             (value.StartsWith('\'') && value.EndsWith('\''))))
        {
            return value[1..^1];
        }

        return value;
    }

    private static string? FindEnvFile(string startDirectory)
    {
        var directory = new DirectoryInfo(startDirectory);

        while (directory is not null)
        {
            var envPath = Path.Combine(directory.FullName, ".env");
            if (File.Exists(envPath))
            {
                return envPath;
            }

            directory = directory.Parent;
        }

        return null;
    }
}
