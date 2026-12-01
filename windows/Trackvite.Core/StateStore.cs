using System.Text.Json;

namespace Trackvite.Core;

public sealed class StateStore(string path)
{
    public const long MaxBytes = 12 * 1024 * 1024;
    public string FilePath { get; } = path;
    public bool ReadOnly { get; private set; }
    public string? Error { get; private set; }
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };
    public SavedState Load()
    {
        try
        {
            if (!File.Exists(FilePath)) return new();
            if (new FileInfo(FilePath).Length > MaxBytes) throw new InvalidDataException("The saved file exceeds 12 MiB.");
            var state = JsonSerializer.Deserialize<SavedState>(File.ReadAllBytes(FilePath), JsonOptions);
            if (state is null || !state.IsValid()) throw new InvalidDataException("Saved data is damaged or belongs to a newer version.");
            // JSON dictionaries lose their comparer; normalize them on every load.
            state.AppSeconds = Normalize(state.AppSeconds);
            foreach (var t in state.Tasks) t.AppSeconds = Normalize(t.AppSeconds);
            return state;
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException or JsonException or ArgumentException or NotSupportedException)
        {
            ReadOnly = true;
            Error = $"{ex.Message} Original data was preserved. Close Trackvite and move state.json aside to start fresh.";
            return new();
        }
    }
    public bool Save(SavedState state)
    {
        if (ReadOnly) return false;
        var temp = FilePath + ".tmp";
        try
        {
            if (!state.IsValid()) throw new InvalidDataException("State validation failed.");
            var bytes = JsonSerializer.SerializeToUtf8Bytes(state, JsonOptions);
            if (bytes.LongLength > MaxBytes) throw new InvalidDataException("Saved data exceeds 12 MiB.");
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(FilePath))!);
            using (var file = new FileStream(temp, FileMode.Create, FileAccess.Write, FileShare.None, 4096, FileOptions.WriteThrough))
            { file.Write(bytes); file.Flush(true); }
            if (File.Exists(FilePath)) File.Replace(temp, FilePath, FilePath + ".bak");
            else File.Move(temp, FilePath);
            Error = null;
            return true;
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException or JsonException)
        {
            Error = $"Could not save: {ex.Message}";
            return false;
        }
        finally { try { if (File.Exists(temp)) File.Delete(temp); } catch (IOException) { } catch (UnauthorizedAccessException) { } }
    }
    private static Dictionary<string, double> Normalize(Dictionary<string, double> source)
    {
        var result = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
        foreach (var (key, value) in source) result[key.ToLowerInvariant()] = result.GetValueOrDefault(key) + value;
        return result;
    }
}
