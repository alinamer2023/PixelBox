using PixelBox.Models;

namespace PixelBox.Services;

public class ImageStateService : IImageStateService
{
    public ImageMetadata? ActiveImage { get; private set; }
    public TransformSettings Transform { get; } = new();
    public ColorSettings Color { get; } = new();
    public CropRect Crop { get; } = new();
    public EditorTab ActiveTab { get; private set; } = EditorTab.Transform;
    public double ZoomLevel { get; private set; } = 1.0;
    public bool HasImage => ActiveImage != null;

    public event Action? OnStateChanged;

    public void SetActiveImage(ImageMetadata image)
    {
        ActiveImage = image;
        Transform.Width = image.OriginalWidth;
        Transform.Height = image.OriginalHeight;
        Transform.X = 450;
        Transform.Y = 120;
        Transform.RotationDegrees = 15;
        Transform.Opacity = 100;
        Crop.IsActive = false;
        Color.Reset();
        ZoomLevel = 1.0;
        NotifyStateChanged();
    }

    public void ClearImage()
    {
        ActiveImage = null;
        Crop.IsActive = false;
        NotifyStateChanged();
    }

    public void SetActiveTab(EditorTab tab)
    {
        ActiveTab = tab;
        NotifyStateChanged();
    }

    public void UpdateTransform(Action<TransformSettings> configure)
    {
        configure(Transform);
        NotifyStateChanged();
    }

    public void UpdateColor(Action<ColorSettings> configure)
    {
        configure(Color);
        NotifyStateChanged();
    }

    public void UpdateCrop(Action<CropRect> configure)
    {
        configure(Crop);
        NotifyStateChanged();
    }

    public void SetZoom(double zoom)
    {
        ZoomLevel = Math.Clamp(zoom, 0.1, 5.0);
        NotifyStateChanged();
    }

    public void ResetZoom()
    {
        ZoomLevel = 1.0;
        NotifyStateChanged();
    }

    public void NotifyStateChanged()
    {
        OnStateChanged?.Invoke();
    }
}
