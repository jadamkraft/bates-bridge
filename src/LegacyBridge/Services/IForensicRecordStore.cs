using LegacyBridge.Models;

namespace LegacyBridge.Services;

public interface IForensicRecordStore
{
    bool TryGetByBatesNumber(string batesNumber, out ForensicRecord? record);
}
