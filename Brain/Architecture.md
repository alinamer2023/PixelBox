# PixelBox - Architectural Blueprint

## Clean Architecture Overview

PixelBox follows Clean Architecture principles within a decoupled Blazor WebAssembly application:

```
+-------------------------------------------------------------+
|                      Presentation Layer                     |
|  Blazor WASM Components (Pages, Panels, Canvas Viewport UI) |
+-------------------------------------------------------------+
                              |
                              v
+-------------------------------------------------------------+
|                      Application Layer                      |
|  State Management, Command Pattern (Undo/Redo), Tool State  |
+-------------------------------------------------------------+
                              |
                              v
+-------------------------------------------------------------+
|                     Domain & Core Layer                     |
|  Entities (ImageMetadata, CropRect), Interfaces, Enums      |
+-------------------------------------------------------------+
                              |
                              v
+-------------------------------------------------------------+
|                     Infrastructure / Engine                 |
|  JavaScript Interop Bridge & HTML5 2D Canvas Engine          |
+-------------------------------------------------------------+
```

## Key Architectural Patterns

### 1. Canvas JS Interop Engine (`pixelbox-canvas.js`)
- Avoids sending high-frequency image byte arrays over the C#/JS interop boundary.
- Stores primary image `ImageBitmap` / `HTMLCanvasElement` directly in JS browser memory.
- C# sends structured commands (`CropCommand`, `TransformCommand`, `FilterCommand`) with numeric parameters.
- Canvas JS interop executes commands natively on HTML5 2D Context / OffscreenCanvas.

### 2. State & Store Pattern (`IImageStateService`)
- Centralized C# reactive state store for active image metadata, tool selection, transform parameters, and UI tabs.
- Triggers `NotifyStateChanged()` events to update Blazor UI components cleanly without unnecessary re-renders.

### 3. Command Pattern for Undo/Redo (`ICommandHistoryManager`)
- Encapsulates every destructive image modification as an `IImageCommand`.
- Executes commands and maintains snapshot state or reversible canvas operations in a double-ended history stack.
