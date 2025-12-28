namespace StringManipulation.Core;

/// <summary>
/// Minimal state holder mirroring the IntelliJ plugin persistent component.
/// </summary>
public sealed class PluginState
{
    public static PluginState Instance { get; } = new();

    public CaseSwitchingSettings CaseSwitchingSettings { get; } = new();

    /// <summary>
    /// When true, case switching will normalize diacritics to ASCII.
    /// </summary>
    public bool NormalizeCaseSwitching { get; set; } = false;

    private PluginState()
    {
    }
}
