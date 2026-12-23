[Setup]
AppName=GymTakip
AppVersion=1.0
DefaultDirName={autopf}\GymTakip
PrivilegesRequired=lowest
DisableProgramGroupPage=yes
DisableDirPage=no
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
OutputDir=C:\Projeler\kurulum
OutputBaseFilename=GymTakipSetup
Compression=lzma2
SolidCompression=yes
WizardStyle=modern

[Languages]
Name: "tr"; MessagesFile: "compiler:Languages\Turkish.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"

[Files]
Source: "C:\Projeler\yayin\*"; DestDir: "{app}"; Excludes: "gymtakip.db*,*.pdb"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\GymTakip"; Filename: "{app}\GymTakip.UI.exe"
Name: "{autodesktop}\GymTakip"; Filename: "{app}\GymTakip.UI.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\GymTakip.UI.exe"; Description: "{cm:LaunchProgram,GymTakip}"; Flags: nowait postinstall skipifsilent