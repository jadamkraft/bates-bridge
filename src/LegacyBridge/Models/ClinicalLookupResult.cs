namespace LegacyBridge.Models;

public sealed class ClinicalLookupResult
{
    public static ClinicalLookupResult Available(ClinicalDataPayload clinicalData) =>
        new() { Status = "available", ClinicalData = clinicalData };

    public static ClinicalLookupResult NotFound() =>
        new() { Status = "not_found" };

    public static ClinicalLookupResult Unavailable() =>
        new() { Status = "unavailable" };

    public string Status { get; init; } = "unavailable";

    public ClinicalDataPayload? ClinicalData { get; init; }
}
