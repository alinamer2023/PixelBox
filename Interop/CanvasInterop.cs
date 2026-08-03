using Microsoft.JSInterop;
using PixelBox.Models;

namespace PixelBox.Interop;

/// <summary>
/// JavaScript interop wrapper for HTML5 2D Canvas operations.
/// </summary>
public class CanvasInterop
{
    private readonly IJSRuntime _jsRuntime;

    public CanvasInterop(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    public ValueTask<bool> InitCanvasAsync(string canvasId)
    {
        return _jsRuntime.InvokeAsync<bool>("PixelBoxCanvas.init", canvasId);
    }

    public ValueTask<bool> LoadImageAsync(string canvasId, string dataUrl)
    {
        return _jsRuntime.InvokeAsync<bool>("PixelBoxCanvas.loadImage", canvasId, dataUrl);
    }

    public ValueTask RenderAsync(string canvasId, TransformSettings transform, ColorSettings color, double zoom)
    {
        return _jsRuntime.InvokeVoidAsync("PixelBoxCanvas.render", canvasId, transform, color, zoom);
    }

    public ValueTask<string> ApplyCropAsync(string canvasId, double x, double y, double width, double height)
    {
        return _jsRuntime.InvokeAsync<string>("PixelBoxCanvas.applyCrop", canvasId, x, y, width, height);
    }

    public ValueTask<string> ApplyResizeAsync(string canvasId, int width, int height)
    {
        return _jsRuntime.InvokeAsync<string>("PixelBoxCanvas.applyResize", canvasId, width, height);
    }

    public ValueTask<string> ConvertFormatAsync(string dataUrl, string format, double quality)
    {
        return _jsRuntime.InvokeAsync<string>("PixelBoxCanvas.convertFormat", dataUrl, format, quality);
    }

    public ValueTask<string> GetCanvasSnapshotAsync(string canvasId)
    {
        return _jsRuntime.InvokeAsync<string>("PixelBoxCanvas.getSnapshot", canvasId);
    }
}
