using System.ComponentModel;
using System.Text.Json;
using LegacyBridge.Models;
using LegacyBridge.Serialization;
using LegacyBridge.Services;
using ModelContextProtocol;
using ModelContextProtocol.Server;

namespace LegacyBridge.Tools;

[McpServerToolType]
public sealed class ForensicMcpTools(IForensicRecordStore store)
{
    [McpServerTool(Name = "get_forensic_record", Title = "Get forensic record")]
    [Description("Returns a legacy forensic metadata row (Bates, audit notes, external MRN) with source_metadata for provenance.")]
    public Task<string> GetForensicRecordAsync(
        [Description("Bates number to look up (e.g. BATES-00001)")] string batesNumber,
        CancellationToken cancellationToken)
    {
        _ = cancellationToken;
        if (string.IsNullOrWhiteSpace(batesNumber))
            throw new McpProtocolException("batesNumber is required.", McpErrorCode.InvalidParams);

        if (!store.TryGetByBatesNumber(batesNumber, out var row) || row is null)
            throw new McpProtocolException($"No forensic record for Bates number '{batesNumber.Trim()}'.", McpErrorCode.InvalidParams);

        var payload = new ForensicToolPayload
        {
            BatesNumber = row.BatesNumber,
            InternalAuditNotes = row.InternalAuditNotes,
            ExternalMrn = row.ExternalMrn,
            SourceMetadata = new SourceMetadataPayload
            {
                BatesNumber = row.BatesNumber,
                PageNumber = row.PageNumber,
                BoundingBox = new BoundingBoxPayload
                {
                    X = row.BoundingBox.X,
                    Y = row.BoundingBox.Y,
                    Width = row.BoundingBox.Width,
                    Height = row.BoundingBox.Height
                }
            }
        };

        var json = JsonSerializer.Serialize(payload, LegacyBridgeJsonContext.Default.ForensicToolPayload);
        return Task.FromResult(json);
    }
}
