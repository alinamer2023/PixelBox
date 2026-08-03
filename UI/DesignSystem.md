# PixelBox - UI Design System & Token Specifications

## Design Philosophy
PixelBox features a premium, ultra-modern dark glassmorphism design tailored for creative professionals and daily users. It features an RTL (Right-To-Left) layout supporting Arabic typography, dark glass panels, high-contrast control inputs, and vibrant primary accent colors (`#3b82f6` blue).

## Color Tokens

```css
:root {
  /* Background Hierarchy */
  --pb-bg-root: #090a0f;
  --pb-bg-surface: #0d0f14;
  --pb-bg-panel: #12151c;
  --pb-bg-card: #161922;
  --pb-bg-glass: rgba(22, 25, 34, 0.75);
  
  /* Borders & Dividers */
  --pb-border-subtle: #1e2330;
  --pb-border-medium: #2a3144;
  --pb-border-active: #3b82f6;
  
  /* Text & Icons */
  --pb-text-primary: #f8fafc;
  --pb-text-secondary: #94a3b8;
  --pb-text-muted: #64748b;
  --pb-text-accent: #60a5fa;
  
  /* Action & Accent Colors */
  --pb-primary: #3b82f6;
  --pb-primary-hover: #2563eb;
  --pb-primary-glow: rgba(59, 130, 246, 0.25);
  --pb-secondary: #1e293b;
  --pb-accent-green: #10b981;
  --pb-accent-red: #ef4444;
  
  /* Viewport Checkered Pattern */
  --pb-checker-light: #1e2330;
  --pb-checker-dark: #12151c;
  
  /* Typography */
  --pb-font-sans: 'Inter', system-ui, -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif;
  --pb-font-arabic: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
}
```

## UI Elements & Controls

### 1. Header Bar
- Height: 60px.
- Logo: `PixelBox` bold white typography on top right.
- Undo/Redo: Center icons (`↶`, `↷`) with hover tooltips and `🔍` zoom toggle.
- Export Button: Blue primary button (`Export`) on top left with smooth hover glow.

### 2. Navigation Tabs (Right Panel in RTL)
- Vertical icons + Arabic text (`تعديل`, `تحويل`, `فلتر`, `ألوان`).
- Active tab state: Blue vertical left indicator bar (`width: 3px`, `#3b82f6`) and highlighted background.

### 3. Tool Settings Control Panel (Left Panel in RTL)
- Dark container (`#12151c`) with subtle borders.
- Header with menu dots (`...`) and tool name (e.g. `تحويل`).
- Position inputs (X, Y), Dimension inputs (W, H) with aspect ratio lock icon (`🔗`).
- Custom range sliders for rotation (`15°`) and transparency/opacity (`100%`).

### 4. Interactive Crop Box & Floating Bar
- Rule-of-thirds grid lines over image canvas.
- Floating dark control bar positioned below active crop selection:
  - Check mark button (`✓`) to apply crop.
  - Cross button (`✕`) to cancel.
  - Aspect ratio preset pills: `4:3`, `16:9`, `1:1`, `حر` (Freeform).
  - Crop button (`قص الصورة`).
