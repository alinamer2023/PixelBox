# PixelBox - Folder Structure & Solution Layout

```
PixelBox/
├── Brain/                          # Central Project Knowledge Base
│   ├── Vision.md                   # Product vision & core philosophy
│   ├── Product.md                  # Detailed product specs & feature breakdown
│   ├── Architecture.md             # Clean architecture blueprint
│   ├── CodingStandards.md          # C# & JS coding standards
│   ├── FolderStructure.md          # Folder tree and solution guide
│   ├── Decisions.md                # Architectural Decision Records (ADRs)
│   ├── TechnicalNotes.md           # Performance & JS canvas interop notes
│   ├── Progress.md                 # Roadmap phase tracker
│   ├── Risks.md                    # Risk management matrix
│   └── FutureIdeas.md              # Long-term backlog & AI roadmap
│
├── UI/                             # Design Specifications & Mockup Reference
│   ├── DesignSystem.md             # Color tokens, fonts, spacing, RTL guidelines
│   ├── LayoutSpecs.md              # Detailed visual component measurements
│   ├── Landing_Upload.png          # UI reference screenshot 1
│   ├── Quick_Tools.png             # UI reference screenshot 2
│   └── Editor_Workbench.png        # UI reference screenshot 3
│
└── src/PixelBox/                   # Main Blazor WebAssembly Application
    ├── Models/                     # Core Domain Entities & DTOs
    │   ├── ImageMetadata.cs        # Dimensions, aspect ratio, MIME type, file size
    │   ├── CropRect.cs             # X, Y, Width, Height, AspectRatio enum
    │   ├── TransformSettings.cs    # Position, Scale, Rotation, Opacity, Flip
    │   ├── ColorSettings.cs        # Brightness, Contrast, Saturation, Exposure
    │   └── FilterType.cs           # Preset filter enumerations
    │
    ├── Services/                   # Application Services & State Management
    │   ├── IImageStateService.cs   # Central reactive image state contract
    │   ├── ImageStateService.cs    # State implementation
    │   ├── ICommandHistoryManager.cs # Undo/Redo history stack manager
    │   ├── CommandHistoryManager.cs
    │   └── IExportService.cs       # Client file download export service
    │
    ├── Interop/                    # JS Interop Bridge
    │   ├── CanvasInterop.cs        # HTML5 Canvas 2D engine interop wrapper
    │   └── FileInterop.cs          # Native browser File API interop wrapper
    │
    ├── Components/                 # UI Components
    │   ├── Common/                 # General UI components
    │   │   ├── HeaderBar.razor     # Header with Logo, Undo/Redo, Export
    │   │   ├── DropZone.razor      # Drag-and-drop file upload zone
    │   │   └── ToolCard.razor      # Dashboard tool card component
    │   ├── Editor/                 # Canvas Workspace & Overlay
    │   │   ├── CanvasWorkspace.razor # Interactive HTML5 Canvas viewport
    │   │   ├── FloatingCropBar.razor # Crop overlay attached toolbar
    │   │   ├── LeftControlPanel.razor # Tool parameter controls
    │   │   └── RightToolbar.razor  # Navigation tabs (Edit, Transform, Filter, Colors)
    │   └── Panels/                 # Tool-specific Settings Panels
    │       ├── TransformPanel.razor
    │       ├── FilterPanel.razor
    │       ├── ColorPanel.razor
    │       └── ResizePanel.razor
    │
    ├── Pages/                      # Application Views
    │   ├── Index.razor             # Landing Page & Dashboard View
    │   ├── QuickTools.razor        # Quick Tools Dashboard View
    │   └── Editor.razor            # Main Workbench View
    │
    └── wwwroot/                    # Web Application Static Assets
        ├── css/
        │   └── pixelbox.css        # PixelBox Dark Glassmorphism CSS Design System
        ├── js/
        │   ├── pixelbox-canvas.js  # HTML5 Canvas 2D JS Engine
        │   └── pixelbox-crop.js    # Interactive crop box handles math
        └── index.html              # HTML5 entry shell with RTL support
```
