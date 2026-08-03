using PixelBox.Models;

namespace PixelBox.Services;

public interface IImageStateService
{
    ImageMetadata? ActiveImage { get; }
    TransformSettings Transform { get; }
    ColorSettings Color { get; }
    CropRect Crop { get; }
    EditorTab ActiveTab { get; }
    double ZoomLevel { get; }
    bool HasImage { get; }

    event Action? OnStateChanged;

    void SetActiveImage(ImageMetadata image);
    void ClearImage();
    void SetActiveTab(EditorTab tab);
    void UpdateTransform(Action<TransformSettings> configure);
    void UpdateColor(Action<ColorSettings> configure);
    void UpdateCrop(Action<CropRect> configure);
    void SetZoom(double zoom);
    void ResetZoom();
    void NotifyStateChanged();
}
