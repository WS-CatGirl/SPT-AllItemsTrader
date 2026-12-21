using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace FurinaTrader.Server;

/// <summary>
/// Server-authoritative cumulative counts of qualified FiR items acquired for
/// "Trust Takes Time - 01". Stored outside the client-writable profile.
/// </summary>
public sealed class TrustTakesTimeProgress
{
    public int Version { get; set; } = 1;
    public Dictionary<string, int> QualifiedCounts { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}

public sealed class TrustTakesTimeStore
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    private readonly string _rootDirectory;
    private readonly Action<string>? _logWarning;
    private readonly ConcurrentDictionary<string, object> _locks = new(StringComparer.Ordinal);

    public TrustTakesTimeStore(string? rootDirectory = null, Action<string>? logWarning = null)
    {
        _rootDirectory = rootDirectory ?? Path.Combine("user", "profileData");
        _logWarning = logWarning;
    }

    public string GetPath(string profileId) =>
        Path.Combine(_rootDirectory, profileId, TrustTakesTimeRules.SidecarModKey + ".json");

    public TrustTakesTimeProgress Load(string profileId)
    {
        lock (GetLock(profileId))
        {
            var path = GetPath(profileId);
            if (!File.Exists(path))
            {
                return new TrustTakesTimeProgress();
            }

            try
            {
                var loaded = JsonSerializer.Deserialize<TrustTakesTimeProgress>(File.ReadAllText(path), JsonOptions);
                if (loaded is null)
                {
                    return new TrustTakesTimeProgress();
                }

                var normalized = new TrustTakesTimeProgress { Version = loaded.Version };
                if (loaded.QualifiedCounts is not null)
                {
                    foreach (var pair in loaded.QualifiedCounts)
                    {
                        normalized.QualifiedCounts[pair.Key] = Math.Max(0, pair.Value);
                    }
                }

                return normalized;
            }
            catch (Exception ex)
            {
                _logWarning?.Invoke($"TrustTakesTime: failed to read sidecar {path}: {ex.Message}; starting with empty provenance.");
                return new TrustTakesTimeProgress();
            }
        }
    }

    public void Save(string profileId, TrustTakesTimeProgress progress)
    {
        lock (GetLock(profileId))
        {
            var path = GetPath(profileId);
            var directory = Path.GetDirectoryName(path)!;
            Directory.CreateDirectory(directory);

            var tempPath = Path.Combine(directory, $"{TrustTakesTimeRules.SidecarModKey}.{Guid.NewGuid():N}.tmp");
            try
            {
                File.WriteAllText(tempPath, JsonSerializer.Serialize(progress, JsonOptions));
                File.Move(tempPath, path, true);
            }
            finally
            {
                if (File.Exists(tempPath))
                {
                    try
                    {
                        File.Delete(tempPath);
                    }
                    catch
                    {
                        // Best-effort cleanup of an unreplaced temporary file.
                    }
                }
            }
        }
    }

    public int GetQualifiedCount(string profileId, string templateId) =>
        Load(profileId).QualifiedCounts.TryGetValue(templateId, out var count) ? Math.Max(0, count) : 0;

    public int AddQualifiedCount(string profileId, string templateId, int delta)
    {
        if (delta <= 0)
        {
            return GetQualifiedCount(profileId, templateId);
        }

        lock (GetLock(profileId))
        {
            var progress = Load(profileId);
            progress.QualifiedCounts.TryGetValue(templateId, out var current);
            var updated = Math.Max(0, current) + delta;
            progress.QualifiedCounts[templateId] = updated;
            Save(profileId, progress);
            return updated;
        }
    }

    private object GetLock(string profileId) =>
        _locks.GetOrAdd(profileId, static _ => new object());
}
