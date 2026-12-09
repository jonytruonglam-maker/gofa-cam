#ifndef AppVersion
  #define AppVersion "1.0.0"
#endif
[Setup]
AppId={{F38BE0D1-1135-4995-8819-A23794802511}
AppName=Hoa Tiêu
AppVersion={#AppVersion}
AppPublisher=Hoa Tiêu
DefaultDirName={localappdata}\Programs\HoaTieu
DefaultGroupName=HoaTieu
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
OutputDir=..\dist
OutputBaseFilename=HoaTieu-Setup
SetupIconFile=app.ico
UninstallDisplayIcon={app}\HoaTieu.exe
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
[Tasks]
Name: "desktopicon"; Description: "Tạo biểu tượng trên màn hình Desktop"; Flags: checkedonce
[Files]
Source: "bin\Release\net48\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
[Icons]
Name: "{autoprograms}\Hoa Tiêu"; Filename: "{app}\HoaTieu.exe"
Name: "{autodesktop}\Hoa Tiêu"; Filename: "{app}\HoaTieu.exe"; Tasks: desktopicon
[Run]
Filename: "{app}\HoaTieu.exe"; Description: "Mở Hoa Tiêu ngay"; Flags: nowait postinstall skipifsilent
