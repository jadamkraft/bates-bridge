using System.ComponentModel;
using System.Text.Json;
using LegacyBridge.Models;
using LegacyBridge.Serialization;
using LegacyBridge.Services;
using ModelContextProtocol;
using ModelContextProtocol.Server;

namespace LegacyBridge.Tools;

[McpServerToolType]
public sealed class ForensicMcpTools(IForensicRecordStore store, IFhirLookupService fhirLookupService)
{
    [McpServerTool(Name = "get_forensic_record", Title = "Get forensic record")]
    [Description("Returns forensic metadata merged with FHIR patient demographics and required source_metadata for provenance.")]
    public async Task<string> GetForensicRecordAsync(
        [Description("Bates number to look up (e.g. BATES-00001)")] string batesNumber,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(batesNumber))
            throw new McpProtocolException("batesNumber is required.", McpErrorCode.InvalidParams);

        if (!store.TryGetByBatesNumber(batesNumber, out var row) || row is null)
            throw new McpProtocolException($"No forensic record for Bates number '{batesNumber.Trim()}'.", McpErrorCode.InvalidParams);

        var clinicalLookup = await fhirLookupService.LookupByMrnAsync(row.ExternalMrn, cancellationToken);

        var payload = new ForensicToolPayload
        {
            BatesNumber = row.BatesNumber,
            InternalAuditNotes = row.InternalAuditNotes,
            InternalAuditStatus = row.InternalAuditStatus,
            ExternalMrn = row.ExternalMrn,
            ClinicalDataStatus = clinicalLookup.Status,
            ClinicalData = clinicalLookup.ClinicalData,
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
        return json;
    }
}
