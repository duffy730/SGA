
[Setup]
AppName=SGA
AppVersion=1.1.3
DefaultDirName={autopf}\SGA
DefaultGroupName=SGA
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
OutputDir=installer
OutputBaseFilename=SGA-Setup
Compression=lzma2
SolidCompression=yes
UninstallDisplayName=SGA - Sistema de Gestão de Atividades
CloseApplications=yes
RestartApplications=no
SetupIconFile=src\SGA.Web\icon.ico
UninstallDisplayIcon={app}\SGA.Web.exe

[Languages]
Name: "brazilianportuguese"; MessagesFile: "compiler:Languages\BrazilianPortuguese.isl"

[Tasks]
Name: "desktopicon"; Description: "Criar atalho na área de trabalho"; Flags: unchecked

[Files]
Source: "publish\SGA\*"; DestDir: "{app}"; Flags: recursesubdirs ignoreversion

[Icons]
Name: "{autoprograms}\SGA"; Filename: "{app}\SGA.Web.exe"
Name: "{autodesktop}\SGA"; Filename: "{app}\SGA.Web.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\SGA.Web.exe"; Description: "Iniciar o SGA agora"; Flags: nowait postinstall skipifsilent

[UninstallRun]
Filename: "taskkill.exe"; Parameters: "/im SGA.Web.exe /f"; Flags: runhidden; RunOnceId: "EncerrarSGA"
