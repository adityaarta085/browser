# BrowserApp (Chromium-based Desktop Browser)

BrowserApp is a modular Windows desktop web browser built with **C# / .NET 8** and **Microsoft Edge WebView2 (Chromium engine)**.

## Implemented capabilities

- Real Chromium rendering via WebView2
- Address bar parsing + search fallback
- Back / forward / reload navigation
- Multi-tab browsing + private tab mode
- Popup blocking baseline (suppresses `window.open`)
- HTTPS-first navigation policy
- Bookmark persistence (JSON)
- History tracking + query API
- Download queue metadata service
- Session restore for open tabs
- Dependency injection + clean layered architecture

## Solution layout

```text
BrowserApp/
  BrowserApp.sln
  Core/        domain models and interfaces
  Engine/      WebView2 integration
  UI/          WPF desktop shell
  Services/    storage/session/history/bookmarks/downloads
  Utils/       utility extension area
  Resources/   static assets/theme placeholders
  Tests/       xUnit tests for core/service behavior
  docs/        build and architecture docs
```

## Build instructions (Windows)

1. Install prerequisites:
   - .NET SDK 8.0+
   - Visual Studio 2022 or Build Tools with WPF workload
   - WebView2 runtime (Evergreen)
2. Restore and build:
   ```powershell
   cd BrowserApp
   dotnet restore BrowserApp.sln
   dotnet build BrowserApp.sln -c Release
   ```
3. Run app:
   ```powershell
   dotnet run --project UI/BrowserApp.UI.csproj
   ```

## Produce installer-ready executable

```powershell
cd BrowserApp
# Single-file publish for Windows x64
dotnet publish UI/BrowserApp.UI.csproj -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true
```

The executable output is generated under:

`UI/bin/Release/net8.0-windows10.0.19041.0/win-x64/publish/`

## Packaging

An Inno Setup template is included at `docs/installer.iss`.
