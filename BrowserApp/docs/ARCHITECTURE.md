# Architecture Overview

## Layers

- **Core**: contracts and immutable domain records.
- **Services**: app-level state management and persistence.
- **Engine**: Chromium adapter around WebView2.
- **UI**: WPF shell and interaction orchestration.

## Key design choices

- SOLID-first decomposition with DI-based registration.
- Asynchronous file I/O for history/bookmarks/download/session metadata.
- Session restore and private mode separation through WebView2 profile selection.
- HTTPS-first + popup suppression in `WebView2BrowserEngine`.

## Future extension points

- Extension hosting surface (MV3-compatible bridge).
- Full download pipeline with progress tracking.
- Cookie/cache inspector with per-site controls.
- Crash recovery and telemetry integration.
