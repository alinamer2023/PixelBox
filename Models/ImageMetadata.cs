namespace PixelBox.Models;

/// <summary>
/// Represents the metadata properties of an ingested image file.
/// </summary>
public class ImageMetadata
{
    public string FileName { get; set; } = string.Empty;
    public string FileType { get; set; } = "image/png";
    public long FileSizeBytes { get; set; }
    public int OriginalWidth { get; set; }
    public int OriginalHeight { get; set; }
    public int DisplayWidth { get; set; }
    public int DisplayHeight { get; set; }
    public double AspectRatio => OriginalHeight == 0 ? 1.0 : (double)OriginalWidth / OriginalHeight;
    public string DataUrl { get; set; } = string.Empty;

    public string FormattedSize
    {
        get
        {
            if (FileSizeBytes < 1024) return $"{FileSizeBytes} B";
            if (FileSizeBytes < 1024 * 1024) return $"{(FileSizeBytes / 1024.0):F1} KB";
            return $"{(FileSizeBytes / (1024.0 * 1024.0)):F2} MB";
        }
    }
}
