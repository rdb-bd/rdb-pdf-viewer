#define MyAppName "RDB PDF Viewer"
#define MyAppVersion "1.0.2"
#define MyAppPublisher "RDB.BD"
#define MyAppExeName "RDB-PDF-Viewer.exe"

[Setup]
AppId={{8F3A2C41-6B7D-4E19-9A52-1C4D5E6F7A8B}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppPublisherURL=https://rdb-bd.github.io/donate/
DefaultDirName={autopf}\RDB PDF Viewer
DefaultGroupName=RDB PDF Viewer
DisableProgramGroupPage=yes
OutputDir=..\dist
OutputBaseFilename=RDB-PDF-Viewer-Setup
SetupIconFile=icon.ico
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
UninstallDisplayIcon={app}\{#MyAppExeName}

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "Create a desktop shortcut"; GroupDescription: "Additional shortcuts:"; Flags: unchecked
Name: "pdfassoc"; Description: "Open PDF files with RDB PDF Viewer"; GroupDescription: "File association:"; Flags: unchecked

[Files]
Source: "..\dist\app\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\RDB PDF Viewer"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\RDB PDF Viewer"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Registry]
Root: HKCU; Subkey: "Software\Classes\.pdf\OpenWithProgids"; ValueType: string; ValueName: "RDBPdfViewer.pdf"; ValueData: ""; Flags: uninsdeletevalue; Tasks: pdfassoc
Root: HKCU; Subkey: "Software\Classes\RDBPdfViewer.pdf"; ValueType: string; ValueName: ""; ValueData: "PDF Document"; Flags: uninsdeletekey; Tasks: pdfassoc
Root: HKCU; Subkey: "Software\Classes\RDBPdfViewer.pdf\DefaultIcon"; ValueType: string; ValueName: ""; ValueData: "{app}\{#MyAppExeName},0"; Tasks: pdfassoc
Root: HKCU; Subkey: "Software\Classes\RDBPdfViewer.pdf\shell\open\command"; ValueType: string; ValueName: ""; ValueData: """{app}\{#MyAppExeName}"" ""%1"""; Tasks: pdfassoc

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "Launch RDB PDF Viewer"; Flags: nowait postinstall skipifsilent
