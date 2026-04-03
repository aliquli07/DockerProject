using System.Text;
using System.Text.Json;
using FreelanceAze_Backend.Application.DTOs.Workspace;
using FreelanceAze_Backend.Application.Interfaces.Infrastructure;

namespace FreelanceAze_Backend.Infrastructure.Services.Documents;

public class JsonTemplateOrderPdfGenerator : IOrderPdfGenerator
{
    private readonly Lazy<OrderTemplateDefinition> _template;

    public JsonTemplateOrderPdfGenerator()
    {
        _template = new Lazy<OrderTemplateDefinition>(LoadTemplate, LazyThreadSafetyMode.ExecutionAndPublication);
    }

    public Task<byte[]> GenerateAsync(WorkspaceOrderDocumentPayloadDto payload, CancellationToken cancellationToken = default)
    {
        var lines = BuildLines(payload, _template.Value);
        var pdfBytes = BuildPdfDocument(lines);
        return Task.FromResult(pdfBytes);
    }

    private static OrderTemplateDefinition LoadTemplate()
    {
        var templatePath = Path.Combine(AppContext.BaseDirectory, "Templates", "order-document-template.json");
        if (!File.Exists(templatePath))
        {
            throw new FileNotFoundException("Order PDF template file was not found.", templatePath);
        }

        var json = File.ReadAllText(templatePath);
        return JsonSerializer.Deserialize<OrderTemplateDefinition>(json) ?? throw new InvalidOperationException("Order PDF template is invalid.");
    }

    private static List<string> BuildLines(WorkspaceOrderDocumentPayloadDto payload, OrderTemplateDefinition template)
    {
        var lines = new List<string>
        {
            template.Title,
            string.Empty,
            ReplaceTokens(template.Introduction, payload),
            string.Empty
        };

        foreach (var section in template.Sections)
        {
            lines.Add(section.Title);

            foreach (var field in section.Fields)
            {
                var value = ResolveFieldValue(payload, field.Key);
                if (!string.IsNullOrWhiteSpace(value))
                {
                    lines.Add($"{field.Label}: {value}");
                }
            }

            lines.Add(string.Empty);
        }

        if (payload.Highlights.Count > 0)
        {
            lines.Add("Delivery highlights");

            foreach (var highlight in payload.Highlights)
            {
                lines.Add($"- {highlight}");
            }

            lines.Add(string.Empty);
        }

        lines.Add(ReplaceTokens(template.Footer, payload));
        return lines;
    }

    private static string ResolveFieldValue(WorkspaceOrderDocumentPayloadDto payload, string key)
    {
        return key switch
        {
            "orderNumber" => payload.OrderNumber,
            "orderId" => payload.OrderId,
            "createdAt" => payload.CreatedAt,
            "amount" => $"{payload.Currency} {payload.Amount:0.##}",
            "serviceTitle" => payload.ServiceTitle,
            "scopeSummary" => payload.ScopeSummary,
            "termsVersion" => payload.TermsVersion,
            "termsAcceptedAt" => payload.TermsAcceptedAt,
            "clientName" => payload.Client.Name,
            "clientEmail" => payload.Client.Email,
            "clientCountry" => payload.Client.Country,
            "freelancerName" => payload.Freelancer.Name,
            "freelancerEmail" => payload.Freelancer.Email,
            "freelancerCountry" => payload.Freelancer.Country,
            _ => string.Empty
        };
    }

    private static string ReplaceTokens(string templateValue, WorkspaceOrderDocumentPayloadDto payload)
    {
        return templateValue
            .Replace("{{OrderNumber}}", payload.OrderNumber)
            .Replace("{{OrderId}}", payload.OrderId)
            .Replace("{{CreatedAt}}", payload.CreatedAt)
            .Replace("{{Amount}}", $"{payload.Currency} {payload.Amount:0.##}")
            .Replace("{{ServiceTitle}}", payload.ServiceTitle)
            .Replace("{{TermsVersion}}", payload.TermsVersion)
            .Replace("{{TermsAcceptedAt}}", payload.TermsAcceptedAt)
            .Replace("{{ClientName}}", payload.Client.Name)
            .Replace("{{FreelancerName}}", payload.Freelancer.Name);
    }

    private static byte[] BuildPdfDocument(List<string> rawLines)
    {
        var wrappedLines = rawLines
            .SelectMany(line => WrapLine(line, 92))
            .ToList();

        const int maxLinesPerPage = 44;
        var pageLines = new List<List<string>>();

        for (var index = 0; index < wrappedLines.Count; index += maxLinesPerPage)
        {
            pageLines.Add(wrappedLines.Skip(index).Take(maxLinesPerPage).ToList());
        }

        if (pageLines.Count == 0)
        {
            pageLines.Add(new List<string> { "Order document" });
        }

        var objects = new Dictionary<int, string>();
        var pageObjectIds = new List<int>();
        var contentObjectIds = new List<int>();
        var nextObjectId = 4;

        foreach (var page in pageLines)
        {
            var contentObjectId = nextObjectId++;
            var pageObjectId = nextObjectId++;
            contentObjectIds.Add(contentObjectId);
            pageObjectIds.Add(pageObjectId);
            objects[contentObjectId] = BuildContentObject(page);
            objects[pageObjectId] = $"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] /Resources << /Font << /F1 3 0 R >> >> /Contents {contentObjectId} 0 R >>";
        }

        objects[1] = "<< /Type /Catalog /Pages 2 0 R >>";
        objects[2] = $"<< /Type /Pages /Count {pageObjectIds.Count} /Kids [ {string.Join(" ", pageObjectIds.Select(id => $"{id} 0 R"))} ] >>";
        objects[3] = "<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica >>";

        using var stream = new MemoryStream();
        using var writer = new StreamWriter(stream, new UTF8Encoding(false), leaveOpen: true);
        writer.Write("%PDF-1.4\n");
        var offsets = new Dictionary<int, long>();

        foreach (var objectId in objects.Keys.OrderBy(id => id))
        {
            writer.Flush();
            offsets[objectId] = stream.Position;
            writer.Write($"{objectId} 0 obj\n{objects[objectId]}\nendobj\n");
        }

        writer.Flush();
        var xrefOffset = stream.Position;
        writer.Write($"xref\n0 {objects.Count + 1}\n");
        writer.Write("0000000000 65535 f \n");

        for (var objectId = 1; objectId <= objects.Count; objectId += 1)
        {
            writer.Write($"{offsets[objectId]:0000000000} 00000 n \n");
        }

        writer.Write($"trailer << /Size {objects.Count + 1} /Root 1 0 R >>\n");
        writer.Write($"startxref\n{xrefOffset}\n%%EOF");
        writer.Flush();
        return stream.ToArray();
    }

    private static string BuildContentObject(IReadOnlyList<string> lines)
    {
        var builder = new StringBuilder();
        builder.Append("BT\n/F1 12 Tf\n16 TL\n50 790 Td\n");

        foreach (var line in lines)
        {
            builder.Append($"({EscapePdfText(line)}) Tj\nT*\n");
        }

        builder.Append("ET");
        var stream = builder.ToString();
        return $"<< /Length {Encoding.ASCII.GetByteCount(stream)} >>\nstream\n{stream}\nendstream";
    }

    private static IEnumerable<string> WrapLine(string line, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(line))
        {
            yield return string.Empty;
            yield break;
        }

        var remaining = line.Trim();

        while (remaining.Length > maxLength)
        {
            var splitIndex = remaining.LastIndexOf(' ', maxLength);
            if (splitIndex <= 0)
            {
                splitIndex = maxLength;
            }

            yield return remaining[..splitIndex].TrimEnd();
            remaining = remaining[splitIndex..].TrimStart();
        }

        if (!string.IsNullOrWhiteSpace(remaining))
        {
            yield return remaining;
        }
    }

    private static string EscapePdfText(string value)
    {
        return value
            .Replace("\\", "\\\\")
            .Replace("(", "\\(")
            .Replace(")", "\\)");
    }

    private sealed class OrderTemplateDefinition
    {
        public string Title { get; set; } = "Order agreement";
        public string Introduction { get; set; } = string.Empty;
        public string Footer { get; set; } = string.Empty;
        public List<OrderTemplateSection> Sections { get; set; } = new();
    }

    private sealed class OrderTemplateSection
    {
        public string Title { get; set; } = string.Empty;
        public List<OrderTemplateField> Fields { get; set; } = new();
    }

    private sealed class OrderTemplateField
    {
        public string Key { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
    }
}
