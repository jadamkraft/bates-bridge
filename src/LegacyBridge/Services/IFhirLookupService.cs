using LegacyBridge.Models;

namespace LegacyBridge.Services;

public interface IFhirLookupService
{
    Task<ClinicalLookupResult> LookupByMrnAsync(string externalMrn, CancellationToken cancellationToken);
}
