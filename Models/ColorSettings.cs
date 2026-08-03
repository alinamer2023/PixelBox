namespace PixelBox.Models;

/// <summary>
/// Preset filter enumerations.
/// </summary>
public enum FilterType
{
    None,
    AutoEnhance,
    Grayscale,
    Sepia,
    Vintage,
    Cool,
    Warm,
    HighContrast
}

/// <summary>
/// Navigation tabs in the editor toolbar.
/// </summary>
public enum EditorTab
{
    Edit,
    Transform,
    Filter,
    Colors
}

/// <summary>
/// Color and image adjustment parameters.
/// </summary>
public class ColorSettings
{
    public int Brightness { get; set; } = 0; // -100 to 100
    public int Contrast { get; set; } = 0;   // -100 to 100
    public int Saturation { get; set; } = 0; // -100 to 100
    public int Exposure { get; set; } = 0;   // -100 to 100
    public int HueRotate { get; set; } = 0;  // 0 to 360
    public int Blur { get; set; } = 0;       // 0 to 20
    public int Invert { get; set; } = 0;     // 0 to 100
    public FilterType ActiveFilter { get; set; } = FilterType.None;

    public void Reset()
    {
        Brightness = 0;
        Contrast = 0;
        Saturation = 0;
        Exposure = 0;
        HueRotate = 0;
        Blur = 0;
        Invert = 0;
        ActiveFilter = FilterType.None;
    }
}
