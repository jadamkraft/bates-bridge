using System.Text.Json.Serialization;

namespace LegacyBridge.Models;

/// <summary>
/// MCP tool JSON payload including required <c>source_metadata</c> for provenance.
/// </summary>
public sealed class ForensicToolPayload
{
    [JsonPropertyName("batesNumber")]
    public string BatesNumber { get; set; } = string.Empty;

    [JsonPropertyName("internalAuditNotes")]
    public string InternalAuditNotes { get; set; } = string.Empty;

    [JsonPropertyName("internalAuditStatus")]
    public string InternalAuditStatus { get; set; } = string.Empty;

    [JsonPropertyName("externalMrn")]
    public string ExternalMrn { get; set; } = string.Empty;

    [JsonPropertyName("clinical_data_status")]
    public string ClinicalDataStatus { get; set; } = "unavailable";

    [JsonPropertyName("clinicalData")]
    public ClinicalDataPayload? ClinicalData { get; set; }

    [JsonPropertyName("source_metadata")]
    public SourceMetadataPayload SourceMetadata { get; set; } = new();
}

public sealed class ClinicalDataPayload
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("gender")]
    public string? Gender { get; set; }

    [JsonPropertyName("birthDate")]
    public string? BirthDate { get; set; }
}

public sealed class SourceMetadataPayload
{
    [JsonPropertyName("BatesNumber")]
    public string BatesNumber { get; set; } = string.Empty;

    [JsonPropertyName("PageNumber")]
    public int PageNumber { get; set; }

    [JsonPropertyName("BoundingBox")]
    public BoundingBoxPayload BoundingBox { get; set; } = new();
}

public sealed class BoundingBoxPayload
{
    [JsonPropertyName("X")]
    public double X { get; set; }

    [JsonPropertyName("Y")]
    public double Y { get; set; }

    [JsonPropertyName("Width")]
    public double Width { get; set; }

    [JsonPropertyName("Height")]
    public double Height { get; set; }
}
