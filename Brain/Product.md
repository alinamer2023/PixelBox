# PixelBox - Product Specifications & Feature Scope

## Functional Requirements

### 1. File Ingestion & Drag-and-Drop
- Drag-and-drop file dropzone with visual hover states.
- File picker dialog fallback.
- Support for `PNG`, `JPEG`, `WEBP`, and `BMP` file formats.
- Parsing of original dimensions (Width x Height), MIME type, aspect ratio, and file size.

### 2. Workbench & Viewport
- Checkered dark background for transparency (alpha channel) visual clarity.
- Canvas viewport with zoom (`🔍`), pan, fit-to-screen, and 1:1 view toggle.
- Global Undo (`↶`) and Redo (`↷`) stack with keyboard shortcuts (`Ctrl+Z`, `Ctrl+Y`).
- Direct export button (`Export`) to download modified image instantly.

### 3. Transform Suite (`تحويل`)
- **Positioning**: Numeric input fields for X and Y image offset coordinates.
- **Dimensions**: Numeric input fields for Width (W) and Height (H) with lock aspect ratio toggle (`🔗`).
- **Rotation**: Smooth slider and numeric display (0° to 360°, default 15° step display) and 90° rotation buttons.
- **Opacity**: Transparency adjustment slider (0% to 100%).
- **Crop Tool**: Interactive 8-handle crop overlay with rule-of-thirds grid lines and attached floating toolbar:
  - Preset aspect ratios: `4:3`, `16:9`, `1:1`, `حر` (Freeform).
  - Apply (`✓`), Cancel (`✕`), and Crop execution (`قص الصورة`).

### 4. Quick Tools Dashboard (`أدوات سريعة`)
- **Batch Resize (`تغيير الحجم دفعة واحدة`)**: Process multiple images to target dimensions.
- **Format Converter (`محول الصيغ`)**: Convert between PNG, JPG, and WEBP.
- **Instant Compression (`ضغط فوري`)**: Compress image size with target quality sliders.
- **Auto Filter (`تصفية تلقائية`)**: One-click automatic color and dynamic range enhancement.

### 5. Color Adjustments (`ألوان`)
- Sliders for Brightness, Contrast, Saturation, Exposure, Hue-Rotate, Blur, and Invert.
- Dynamic matrix application with live canvas rendering.

### 6. Filter Engine (`فلتر`)
- Preset visual filters: Grayscale, Sepia, Vintage, Cool, Warm, High Contrast, Auto Enhance.
