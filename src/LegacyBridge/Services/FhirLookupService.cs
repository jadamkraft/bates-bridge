using Hl7.Fhir.Model;
using Hl7.Fhir.Rest;
using LegacyBridge.Models;

namespace LegacyBridge.Services;

public sealed class FhirLookupService(
    IHttpMessageHandlerFactory messageHandlerFactory,
    ILogger<FhirLookupService> logger) : IFhirLookupService
{
    internal const string FhirHttpClientName = "hapi-fhir";
    private const string FhirBaseUrl = "https://hapi.fhir.org/baseR4";

    public async Task<ClinicalLookupResult> LookupByMrnAsync(string externalMrn, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(externalMrn))
            return ClinicalLookupResult.NotFound();

        try
        {
            var endpoint = new Uri(FhirBaseUrl, UriKind.Absolute);
            var handler = messageHandlerFactory.CreateHandler(FhirHttpClientName);

            var settings = new FhirClientSettings
            {
                VerifyFhirVersion = false,
                Timeout = 10_000
            };

            using var fhirClient = new FhirClient(endpoint, settings, handler);
            var bundle = await fhirClient.SearchAsync<Patient>(
                new SearchParams().Where($"identifier={externalMrn.Trim()}"));

            var patient = bundle?
                .Entry?
                .Select(e => e.Resource)
                .OfType<Patient>()
                .FirstOrDefault();

            if (patient is null)
                return ClinicalLookupResult.NotFound();

            var name = patient.Name?.FirstOrDefault()?.ToString();
            var gender = patient.Gender?.ToString()?.ToLowerInvariant();
            var birthDate = patient.BirthDate;

            return ClinicalLookupResult.Available(new ClinicalDataPayload
            {
                Name = string.IsNullOrWhiteSpace(name) ? "Unknown" : name,
                Gender = gender,
                BirthDate = birthDate
            });
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            logger.LogWarning("FHIR lookup timed out for MRN {ExternalMrn}", externalMrn);
            return ClinicalLookupResult.Unavailable();
        }
        catch (Exception ex) when (IsTransientFhirFailure(ex))
        {
            logger.LogWarning(ex, "FHIR lookup unavailable for MRN {ExternalMrn}", externalMrn);
            return ClinicalLookupResult.Unavailable();
        }
    }

    private static bool IsTransientFhirFailure(Exception exception) =>
        exception is FhirOperationException
        or HttpRequestException
        or IOException
        or TaskCanceledException;
}
