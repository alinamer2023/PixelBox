using Microsoft.JSInterop;

namespace PixelBox.Services;

public interface IExportService
{
    ValueTask ExportImageAsync(string canvasId, string fileName, string format, double quality);
}

public class ExportService : IExportService
{
    private readonly IJSRuntime _jsRuntime;

    public ExportService(IJSRuntime jsRuntime)
    {
        _jsRuntime = jsRuntime;
    }

    public async ValueTask ExportImageAsync(string canvasId, string fileName, string format, double quality)
    {
        await _jsRuntime.InvokeVoidAsync("PixelBoxCanvas.exportImage", canvasId, fileName, format, quality);
    }
}
