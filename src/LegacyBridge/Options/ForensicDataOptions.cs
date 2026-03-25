namespace LegacyBridge.Options;

public sealed class ForensicDataOptions
{
    public const string SectionName = "ForensicData";

    public string MockDataRelativePath { get; set; } = "Data/legacy-forensic-mock.json";
}
