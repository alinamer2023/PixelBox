# PixelBox - Risk Management & Mitigation Matrix

| Risk ID | Risk Description | Severity | Probability | Mitigation Strategy |
|---|---|---|---|---|
| **RSK-001** | Browser Out of Memory (OOM) crash when loading extremely large high-res images (e.g. 8K/10K photos). | High | Medium | Implement canvas downscaling limit for display viewport; use OffscreenCanvas tiling and release unneeded bitmaps. |
| **RSK-002** | Safari / Mobile WebKit canvas `toDataURL` export format limitations for WEBP files. | Medium | Low | Feature-detect WEBP export support in JS interop and fallback gracefully to PNG/JPEG with user notification. |
| **RSK-003** | Loss of original image resolution upon multiple interactive transform steps. | High | Low | Store pristine source `ImageBitmap` in JS memory and compute cumulative transformations non-destructively until export bake. |
| **RSK-004** | RTL layout alignment bugs with crop handle coordinates. | Medium | Low | Explicitly map drag math in canvas normalized coordinates independent of CSS layout direction. |
