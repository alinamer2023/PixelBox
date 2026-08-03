# PixelBox - Technical Notes & Performance Considerations

## Canvas & Memory Management
1. **DevicePixelRatio Scaling**:
   - To maintain crisp visual rendering on high-DPI (Retina) displays, the display canvas element dimensions are scaled using `window.devicePixelRatio`.
2. **ImageBitmap Usage**:
   - `createImageBitmap()` is used to asynchronously decode image files off the main UI thread.
3. **Memory Cleanup**:
   - Active `HTMLCanvasElement` and `ImageBitmap` references are garbage-collected upon unloading images to prevent memory bloat during multi-image editing sessions.

## High-Performance Filters & Color Adjustments
- Composite CSS filters (`ctx.filter = 'brightness(...) contrast(...) hue-rotate(...)'`) are hardware-accelerated by modern browser compositing engines.
- Destructive canvas bakes draw the composite filter stack directly onto offscreen target canvases during export or crop operations.

## RTL Layout Coordinates
- X/Y positioning and drag handles in crop box components account for right-to-left layout offsets so drag interactions align accurately with cursor coordinates.
