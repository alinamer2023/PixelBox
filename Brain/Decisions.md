# PixelBox - Architectural Decision Records (ADRs)

## ADR-001: 100% Client-Side Processing Architecture
- **Date**: 2026-08-03
- **Status**: Approved
- **Context**: Image processing applications traditionally send images to a backend server for processing.
- **Decision**: All image processing in PixelBox will execute exclusively inside the browser using HTML5 Canvas 2D and JS Interop.
- **Rationale**: Ensures zero server bandwidth/hosting costs, complete user privacy, instantaneous real-time preview feedback, and offline capabilities.

## ADR-002: HTML5 Canvas JS Interop vs Pure C# ImageSharp WebAssembly
- **Date**: 2026-08-03
- **Status**: Approved
- **Context**: Image Sharp Wasm compiles heavy C# pixel processing algorithms into WebAssembly, while HTML5 Canvas JS Interop uses native browser hardware-accelerated 2D context APIs.
- **Decision**: Use HTML5 Canvas JS Interop (`pixelbox-canvas.js`) as the primary image engine.
- **Rationale**: HTML5 Canvas utilizes browser hardware acceleration (GPU), offers zero Wasm binary memory overhead, and renders real-time CSS filter matrix transformations smoothly at 60 FPS.

## ADR-003: RTL-First Dark Glassmorphic Design System
- **Date**: 2026-08-03
- **Status**: Approved
- **Context**: UI design mockups specify Arabic UI text (`احترافية التعديل، مباشرة في متصفحك`, `تحويل`, `فلتر`, `ألوان`) with a sleek dark glassmorphism aesthetic (`#0d0f12`).
- **Decision**: Build a custom CSS design system (`pixelbox.css`) with native RTL direction (`dir="rtl"`), CSS variables, custom range sliders, glassmorphic panel blurs, and flexbox/grid containers.
- **Rationale**: Guarantees pixel-perfect fidelity to provided UI mockups without framework bloat.

## ADR-004: Routing Consolidation to Prevent Ambiguous Route Exceptions
- **Date**: 2026-08-03
- **Status**: Approved
- **Context**: Default template file `Home.razor` and application primary view `Index.razor` both mapped to root route (`/`), causing a Blazor runtime `System.InvalidOperationException`.
- **Decision**: Removed legacy boilerplate template views (`Home.razor`, `Counter.razor`, `Weather.razor`) and consolidated root page routing into `Index.razor`.
- **Rationale**: Ensures clean, unambiguous Blazor WebAssembly routing and removes dead code.
