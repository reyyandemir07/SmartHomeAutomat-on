; Akıllı Ev Otomasyonu kurulum betiği (Inno Setup 6)
; 1) dotnet publish WinFormsApp1 -c Release -r win-x64 --self-contained true -o Kurulum\Yayin
; 2) ISCC.exe Kurulum\setup.iss   ->  Kurulum\Cikti\AkilliEvKurulum.exe
; Yayin ve Cikti klasörleri repoya eklenmez: DevExpress deneme lisansı bileşen dosyalarının dağıtılmasına izin vermez.

#ifndef Kaynak
  #define Kaynak "Yayin"
#endif

[Setup]
AppId={{7C1F0F0E-5B0B-4C0B-9B53-0E1C6A2F4D11}
AppName=Akıllı Ev Otomasyonu
AppVersion=1.0
AppPublisher=Reyyan Demir
; Veritabanı uygulama klasöründe oluştuğu için yazılabilir bir konuma, yönetici izni istemeden kurulur.
PrivilegesRequired=lowest
DefaultDirName={localappdata}\Programs\AkilliEvOtomasyonu
DefaultGroupName=Akıllı Ev Otomasyonu
DisableWelcomePage=no
DisableDirPage=no
DisableProgramGroupPage=yes
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
OutputDir=Cikti
OutputBaseFilename=AkilliEvKurulum
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
UninstallDisplayName=Akıllı Ev Otomasyonu

[Languages]
Name: "turkish"; MessagesFile: "compiler:Languages\Turkish.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
Source: "{#Kaynak}\*"; DestDir: "{app}"; Excludes: "*.pdb,*.db"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\Akıllı Ev Otomasyonu"; Filename: "{app}\WinFormsApp1.exe"
Name: "{autodesktop}\Akıllı Ev Otomasyonu"; Filename: "{app}\WinFormsApp1.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\WinFormsApp1.exe"; Description: "{cm:LaunchProgram,Akıllı Ev Otomasyonu}"; Flags: nowait postinstall skipifsilent
