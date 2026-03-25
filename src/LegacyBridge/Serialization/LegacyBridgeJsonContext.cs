using System.Text.Json.Serialization;
using LegacyBridge.Models;

namespace LegacyBridge.Serialization;

[JsonSerializable(typeof(ForensicDataFile))]
[JsonSerializable(typeof(ForensicToolPayload))]
internal sealed partial class LegacyBridgeJsonContext : JsonSerializerContext;
