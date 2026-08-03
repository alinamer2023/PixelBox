# PixelBox - Coding Standards & Engineering Guidelines

## C# & Blazor Guidelines
1. **Naming Conventions**:
   - `PascalCase` for class names, methods, properties, public fields, and Blazor component names (`TransformPanel.razor`).
   - `camelCase` for private fields, method parameters, and local variables.
   - Interface names must begin with `I` (e.g., `ICanvasEngine`).
2. **Component Isolation**:
   - Keep Blazor components focused on presentation logic.
   - Move business state logic to injected Scoped services.
   - Use `EventCallback` for child-to-parent component communication.
3. **Documentation**:
   - Write XML documentation comments (`/// <summary>`) for all public classes, methods, and interfaces.
4. **Error Handling**:
   - Graceful try-catch boundaries around JS Interop calls.
   - User notification UI fallback on invalid file types or canvas memory errors.

## JavaScript & Canvas Interop Guidelines
1. **Modular Architecture**: Use ES6 module pattern with scoped namespaces (`window.PixelBoxCanvas`).
2. **Performance**: Avoid memory leaks by explicitly releasing `ImageBitmap` and `OffscreenCanvas` contexts when images are unloaded.
3. **Type Safety**: Validate all arguments received from Blazor interop before execution.
