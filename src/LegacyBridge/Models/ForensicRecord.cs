using System.Text.Json.Serialization;

namespace LegacyBridge.Models;

public sealed class ForensicDataFile
{
    [JsonPropertyName("records")]
    public List<ForensicRecord> Records { get; set; } = [];
}

public sealed class ForensicRecord
{
    [JsonPropertyName("batesNumber")]
    public string BatesNumber { get; set; } = string.Empty;

    [JsonPropertyName("internalAuditNotes")]
    public string InternalAuditNotes { get; set; } = string.Empty;

    [JsonPropertyName("internalAuditStatus")]
    public string InternalAuditStatus { get; set; } = string.Empty;

    [JsonPropertyName("externalMrn")]
    public string ExternalMrn { get; set; } = string.Empty;

    [JsonPropertyName("pageNumber")]
    public int PageNumber { get; set; }

    [JsonPropertyName("boundingBox")]
    public BoundingBox BoundingBox { get; set; } = new();
}

public sealed class BoundingBox
{
    [JsonPropertyName("x")]
    public double X { get; set; }

    [JsonPropertyName("y")]
    public double Y { get; set; }

    [JsonPropertyName("width")]
    public double Width { get; set; }

    [JsonPropertyName("height")]
    public double Height { get; set; }
}
