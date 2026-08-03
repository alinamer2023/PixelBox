namespace PixelBox.Models;

/// <summary>
/// Controls image spatial placement, sizing, rotation, and opacity.
/// </summary>
public class TransformSettings
{
    public int X { get; set; } = 450;
    public int Y { get; set; } = 120;
    public int Width { get; set; } = 1024;
    public int Height { get; set; } = 768;
    public bool LockAspectRatio { get; set; } = true;
    public int RotationDegrees { get; set; } = 15;
    public int Opacity { get; set; } = 100;
    public bool FlipHorizontal { get; set; } = false;
    public bool FlipVertical { get; set; } = false;
}
