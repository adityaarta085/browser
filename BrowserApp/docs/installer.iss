[Setup]
AppName=BrowserApp
AppVersion=1.0.0
DefaultDirName={autopf}\BrowserApp
DefaultGroupName=BrowserApp
OutputDir=.
OutputBaseFilename=BrowserAppInstaller
Compression=lzma
SolidCompression=yes
WizardStyle=modern

[Files]
Source: "..\UI\bin\Release\net8.0-windows10.0.19041.0\win-x64\publish\*"; DestDir: "{app}"; Flags: recursesubdirs

[Icons]
Name: "{autoprograms}\BrowserApp"; Filename: "{app}\BrowserApp.UI.exe"
Name: "{autodesktop}\BrowserApp"; Filename: "{app}\BrowserApp.UI.exe"

[Run]
Filename: "{app}\BrowserApp.UI.exe"; Description: "Launch BrowserApp"; Flags: nowait postinstall skipifsilent
