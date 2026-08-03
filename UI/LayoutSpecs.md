# PixelBox - Visual Layout Specifications

## Screen 1: Landing Page & File Ingestion (`UI/Landing_Upload.png`)
- **Header**: Top navigation bar with `PixelBox` logo right-aligned.
- **Hero Title**: Centered `احترافية التعديل، مباشرة في متصفحك` (Font size: 2rem, Font weight: 700).
- **Hero Subtitle**: Centered `محرر صور سريع، آمن، ولا يتطلب أي تثبيت...` (Font size: 0.95rem, color: `--pb-text-secondary`).
- **Dropzone Area**:
  - Max width: 680px, Height: 260px.
  - Border: 2px dashed `--pb-border-medium`, rounded corners (16px).
  - Center icon: Upload icon inside circle button.
  - Primary text: `اسحب وأفلت الصورة هنا`.
  - Secondary text: `أو انقر لتصفح الملفات`.
  - Format badges: `WEBP`, `JPG`, `PNG` dark pills.
- **Feature Cards**:
  - 3-column grid below dropzone.
  - Card 1: `خصوصية تامة` (Complete Privacy).
  - Card 2: `سرعة فائقة (Hardware Acceleration)` (Ultra Speed).
  - Card 3: `بدون تثبيت` (No Installation).

## Screen 2: Quick Tools Dashboard (`UI/Quick_Tools.png`)
- Title: `أدوات سريعة` (Right-aligned, Font size: 1.5rem).
- 4-column card grid:
  1. `تغيير الحجم دفعة واحدة` (Batch Resize)
  2. `محول الصيغ` (Format Converter)
  3. `ضغط فوري` (Instant Compression)
  4. `تصفية تلقائية` (Auto Filter)

## Screen 3: Editor Workbench (`UI/Editor_Workbench.png`)
- **Left Panel (Tool Controls)**: Width: 260px. Contains position (X, Y), size (W, H, Lock), rotation slider, opacity slider.
- **Center Canvas Viewport**: Flex 1. Checkered dark background canvas workspace with zoom/pan controls.
- **Right Toolbar (Tabs)**: Width: 90px. Vertical list with icons & labels (`تعديل`, `تحويل`, `فلتر`, `ألوان`).
- **Floating Crop Bar**: Positioned directly under crop box. Dark pill shape containing `✓`, `✕`, `|`, `4:3`, `16:9`, `1:1`, `حر`, `قص الصورة`.
