using System.Net.Http.Json;
using System.Text.Json;
using FreelanceAze_Backend.Application.Common.Responses;
using FreelanceAze_Backend.Application.DTOs.Workspace;
using FreelanceAze_Backend.Infrastructure.Settings;
using Microsoft.Extensions.Logging;

namespace FreelanceAze_Backend.Infrastructure.Services.Documents;

internal sealed class OrderDocumentWorkerApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly HttpClient _httpClient;
    private readonly ILogger<OrderDocumentWorkerApiClient> _logger;

    public OrderDocumentWorkerApiClient(HttpClient httpClient, ILogger<OrderDocumentWorkerApiClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<WorkspaceOrderDocumentWorkItemDto> GetWorkItemAsync(Guid proposalId, string initiatedByUserId, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.GetAsync(
            $"/api/internal/order-documents/{proposalId}/work-item?initiatedByUserId={Uri.EscapeDataString(initiatedByUserId)}",
            cancellationToken);

        return await ReadResponseAsync<WorkspaceOrderDocumentWorkItemDto>(response, cancellationToken);
    }

    public async Task<WorkspaceOrderDocumentDto> CompleteAsync(Guid proposalId, WorkspaceOrderDocumentCompletionRequestDto request, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.PostAsJsonAsync(
            $"/api/internal/order-documents/{proposalId}/completion",
            request,
            JsonOptions,
            cancellationToken);

        return await ReadResponseAsync<WorkspaceOrderDocumentDto>(response, cancellationToken);
    }

    private async Task<T> ReadResponseAsync<T>(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            _logger.LogError("Order document worker API call failed with status {StatusCode}: {Body}", response.StatusCode, body);
            throw new HttpRequestException($"Order document worker API call failed with status {(int)response.StatusCode}.");
        }

        var apiResponse = JsonSerializer.Deserialize<ApiResponse<T>>(body, JsonOptions);
        if (apiResponse is null || !apiResponse.Success || apiResponse.Data is null)
        {
            throw new InvalidOperationException("Order document worker API returned an invalid response.");
        }

        return apiResponse.Data;
    }
}
