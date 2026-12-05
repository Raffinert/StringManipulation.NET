using System.Text.Json;
using StringManipulation.Core;

namespace StringManipulation.VisualStudio;

/// <summary>
/// Stores non-sensitive dialog configuration in the current user's local profile.
/// Selection text and multi-replace rules are intentionally excluded.
/// </summary>
internal sealed class DialogStateStore
{
    private const int RecentCommandLimit = 12;
    private static readonly JsonSerializerOptions SerializerOptions = new() { WriteIndented = true };
    private readonly object _gate = new();
    private readonly string _path;

    public static DialogStateStore Instance { get; } = new();

    /// <summary>
    /// Raised after the recent-manipulation history changes so menu items that
    /// display it can refresh their titles and enabled state.
    /// </summary>
    public event EventHandler? RecentCommandsChanged;

    private DialogStateStore()
    {
        _path = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "StringManipulation.VisualStudio",
            "dialog-state.json");
    }

    public DialogState Load()
    {
        lock (_gate)
        {
            return Read();
        }
    }

    public void Update(Action<DialogState> update)
    {
        lock (_gate)
        {
            var state = Read();
            update(state);
            Write(state);
        }
    }

    public void AddRecent(RecentCommand command)
    {
        Update(state =>
        {
            state.RecentCommands ??= new List<RecentCommand>();
            state.RecentCommands.RemoveAll(existing => existing.HasSameConfigurationAs(command));
            state.RecentCommands.Insert(0, command);
            if (state.RecentCommands.Count > RecentCommandLimit)
            {
                state.RecentCommands.RemoveRange(RecentCommandLimit, state.RecentCommands.Count - RecentCommandLimit);
            }
        });

        RecentCommandsChanged?.Invoke(this, EventArgs.Empty);
    }

    private DialogState Read()
    {
        try
        {
            if (!File.Exists(_path))
            {
                return new DialogState();
            }

            var state = JsonSerializer.Deserialize<DialogState>(File.ReadAllText(_path), SerializerOptions) ?? new DialogState();
            state.RecentCommands ??= new List<RecentCommand>();
            return state;
        }
        catch (IOException)
        {
            return new DialogState();
        }
        catch (UnauthorizedAccessException)
        {
            return new DialogState();
        }
        catch (JsonException)
        {
            return new DialogState();
        }
    }

    private void Write(DialogState state)
    {
        try
        {
            var directory = Path.GetDirectoryName(_path)!;
            Directory.CreateDirectory(directory);
            var temporaryPath = _path + ".tmp";
            File.WriteAllText(temporaryPath, JsonSerializer.Serialize(state, SerializerOptions));
            File.Move(temporaryPath, _path, overwrite: true);
        }
        catch (IOException)
        {
            // Commands continue to work when state cannot be written.
        }
        catch (UnauthorizedAccessException)
        {
            // Commands continue to work when state cannot be written.
        }
    }
}

internal sealed class DialogState
{
    public string? SwitchCaseStyle { get; set; }
    public string? EncodeDecodeAction { get; set; }
    public string? EncodeDecodeMode { get; set; }
    public string? TransformOperation { get; set; }
    public string? TransformMode { get; set; }
    public string? TransformParameter { get; set; }
    public List<RecentCommand>? RecentCommands { get; set; } = new();
}
