namespace PixelBox.Models;

/// <summary>
/// Preset aspect ratios for crop operations.
/// </summary>
public enum CropPreset
{
    Free,
    Square1x1,
    Ratio4x3,
    Ratio16x9
}

/// <summary>
/// Represents the rectangle crop parameters in percentages (0 to 100).
/// </summary>
public class CropRect
{
    public double XPercent { get; set; } = 10.0;
    public double YPercent { get; set; } = 10.0;
    public double WidthPercent { get; set; } = 80.0;
    public double HeightPercent { get; set; } = 80.0;
    public CropPreset Preset { get; set; } = CropPreset.Free;
    public bool IsActive { get; set; } = false;

    public void ApplyPreset(CropPreset preset, double containerWidth, double containerHeight)
    {
        Preset = preset;
        if (preset == CropPreset.Free) return;

        double targetRatio = preset switch
        {
            CropPreset.Square1x1 => 1.0,
            CropPreset.Ratio4x3 => 4.0 / 3.0,
            CropPreset.Ratio16x9 => 16.0 / 9.0,
            _ => 1.0
        };

        // Adjust HeightPercent based on ratio
        double currentW = WidthPercent;
        double currentH = currentW / targetRatio;

        if (currentH > 90)
        {
            currentH = 80;
            currentW = currentH * targetRatio;
        }

        WidthPercent = Math.Clamp(currentW, 10, 90);
        HeightPercent = Math.Clamp(currentH, 10, 90);
        XPercent = (100 - WidthPercent) / 2;
        YPercent = (100 - HeightPercent) / 2;
    }
}
