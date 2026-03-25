using System.Text.Json;
using LegacyBridge.Models;
using LegacyBridge.Options;
using LegacyBridge.Serialization;
using Microsoft.Extensions.Options;

namespace LegacyBridge.Services;

public sealed class ForensicRecordStore(
    IHostEnvironment environment,
    IOptions<ForensicDataOptions> options,
    ILogger<ForensicRecordStore> logger) : IForensicRecordStore
{
    private readonly Dictionary<string, ForensicRecord> _byBates = Load(environment, options, logger);

    private static Dictionary<string, ForensicRecord> Load(
        IHostEnvironment environment,
        IOptions<ForensicDataOptions> options,
        ILogger logger)
    {
        var map = new Dictionary<string, ForensicRecord>(StringComparer.OrdinalIgnoreCase);
        var relative = options.Value.MockDataRelativePath;
        var path = Path.Combine(environment.ContentRootPath, relative);
        if (!File.Exists(path))
        {
            logger.LogError("Forensic mock data not found at {Path}", path);
            throw new FileNotFoundException("Forensic mock data file is missing.", path);
        }

        var json = File.ReadAllText(path);
        var file = JsonSerializer.Deserialize(json, LegacyBridgeJsonContext.Default.ForensicDataFile);
        if (file?.Records is null or { Count: 0 })
        {
            logger.LogWarning("Forensic mock data contained no records at {Path}", path);
            return map;
        }

        foreach (var record in file.Records)
        {
            if (string.IsNullOrWhiteSpace(record.BatesNumber))
            {
                logger.LogWarning("Skipping forensic record with empty Bates number");
                continue;
            }

            if (!map.TryAdd(record.BatesNumber.Trim(), record))
                logger.LogWarning("Duplicate Bates number {Bates} in mock data; keeping first", record.BatesNumber);
        }

        logger.LogInformation("Loaded {Count} forensic mock records", map.Count);
        return map;
    }

    public bool TryGetByBatesNumber(string batesNumber, out ForensicRecord? record)
    {
        record = null;
        if (string.IsNullOrWhiteSpace(batesNumber))
            return false;
        return _byBates.TryGetValue(batesNumber.Trim(), out record);
    }
}
