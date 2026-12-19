; Instalador de NoBlackZone (Inno Setup 6). Se compila con build.ps1 -Installer
#define Exe "..\dist\NoBlackZone.exe"
#define Version GetVersionNumbersString(Exe)

[Setup]
AppId={{6E0B7C52-3C1F-4B57-9A55-2B1C7B0E9D41}
AppName=NoBlackZone
AppVersion={#Version}
AppVerName=NoBlackZone {#Version}
AppPublisher=jesus1pinilla
AppPublisherURL=https://github.com/jesus1pinilla/NoBlackZone
AppSupportURL=https://github.com/jesus1pinilla/NoBlackZone/issues
AppUpdatesURL=https://github.com/jesus1pinilla/NoBlackZone/releases
VersionInfoVersion={#Version}
; Solo para el usuario actual: no pide administrador
PrivilegesRequired=lowest
DefaultDirName={localappdata}\Programs\NoBlackZone
DisableProgramGroupPage=yes
MinVersion=10.0
OutputDir=..\dist
OutputBaseFilename=NoBlackZone-Instalador
Compression=lzma2
SolidCompression=yes
SetupIconFile=..\assets\NoBlackZone.ico
UninstallDisplayIcon={app}\NoBlackZone.exe
; Las versiones anteriores a la 6.6 no admiten PNG ni el modo oscuro
#if Ver >= EncodeVer(6,6,0)
WizardStyle=modern dark
WizardSmallImageFile=..\dist\instalador.png
#else
WizardStyle=modern
#endif
; De cerrar la app se encarga el codigo de abajo
CloseApplications=no

[Languages]
Name: "es"; MessagesFile: "compiler:Languages\Spanish.isl"
Name: "en"; MessagesFile: "compiler:Default.isl"

[CustomMessages]
es.StillOpen=NoBlackZone está en ejecución.%n%nHaga clic derecho en su icono, en el área de notificación de la barra de tareas, y seleccione Salir. A continuación, pulse Reintentar.
en.StillOpen=NoBlackZone is running.%n%nRight-click its icon in the notification area of the taskbar and select Exit. Then select Retry.
es.MustClose=Es necesario cerrar NoBlackZone para continuar.
en.MustClose=NoBlackZone must be closed to continue.
es.RemoveSettings=¿Desea eliminar también los perfiles y la configuración?%n%nSi tiene previsto volver a instalar NoBlackZone, seleccione No.
en.RemoveSettings=Do you also want to delete the profiles and settings?%n%nIf you plan to reinstall NoBlackZone, select No.

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
Source: "{#Exe}"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\LICENSE"; DestDir: "{app}"; DestName: "LICENSE.txt"; Flags: ignoreversion

[Icons]
Name: "{autoprograms}\NoBlackZone"; Filename: "{app}\NoBlackZone.exe"
Name: "{autodesktop}\NoBlackZone"; Filename: "{app}\NoBlackZone.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\NoBlackZone.exe"; Description: "{cm:LaunchProgram,NoBlackZone}"; Flags: nowait postinstall skipifsilent

[Code]
const
  RunKey = 'Software\Microsoft\Windows\CurrentVersion\Run';
  Mutex = 'NoBlackZone_instancia';

var
  RunningExe: String;   // version abierta al instalar; de ahi salen los ajustes

function OpenEvent(Access: LongWord; Inherit: Boolean; Name: String): LongWord; external 'OpenEventW@kernel32.dll stdcall';
function SetEvent(Handle: LongWord): Boolean; external 'SetEvent@kernel32.dll stdcall';
function CloseHandle(Handle: LongWord): Boolean; external 'CloseHandle@kernel32.dll stdcall';

function SettingsDir: String;
begin
  Result := ExpandConstant('{localappdata}\NoBlackZone');
end;

function FindRunningExe: String;
var
  Locator, Service, Found: Variant;
begin
  Result := '';
  try
    Locator := CreateOleObject('WbemScripting.SWbemLocator');
    Service := Locator.ConnectServer('.', 'root\cimv2');
    Found := Service.ExecQuery('SELECT ExecutablePath FROM Win32_Process WHERE Name = ''NoBlackZone.exe''');
    if Found.Count > 0 then Result := Found.ItemIndex(0).ExecutablePath;
  except
    Log('No se ha podido buscar la version abierta: ' + GetExceptionMessage);
  end;
end;

// Pide a la app que se cierre (desde la 1.3) para que quite el color. Si no puede, lo hace el usuario.
function CloseApp: Boolean;
var
  Event: LongWord;
  I: Integer;
begin
  Result := not CheckForMutexes(Mutex);
  if Result then exit;
  Event := OpenEvent(2, False, 'NoBlackZone_cerrar');
  if Event <> 0 then
  begin
    SetEvent(Event); CloseHandle(Event);
    for I := 1 to 50 do
      if CheckForMutexes(Mutex) then Sleep(100);
  end;
  while CheckForMutexes(Mutex) do
    if SuppressibleMsgBox(CustomMessage('StillOpen'), mbInformation, MB_RETRYCANCEL, IDCANCEL) = IDCANCEL then exit;
  Sleep(300);
  Result := True;
end;

function PrepareToInstall(var NeedsRestart: Boolean): String;
begin
  Result := '';
  RunningExe := FindRunningExe;
  if not CloseApp then Result := CustomMessage('MustClose');
end;

function StartupExe: String;
begin
  Result := '';
  if RegQueryStringValue(HKCU, RunKey, 'NoBlackZone', Result) then
  begin
    StringChangeEx(Result, ' --bandeja', '', True);
    Result := RemoveQuotes(Trim(Result));
  end;
end;

procedure ImportFrom(Dir: String);
var
  Target: String;
begin
  Target := SettingsDir + '\NoBlackZone.json';
  if (Dir = '') or FileExists(Target) or not FileExists(AddBackslash(Dir) + 'NoBlackZone.json') then exit;
  ForceDirectories(SettingsDir);
  if CopyFile(AddBackslash(Dir) + 'NoBlackZone.json', Target, True) then Log('Ajustes copiados de ' + Dir);
end;

procedure CurStepChanged(CurStep: TSetupStep);
begin
  if CurStep <> ssPostInstall then exit;
  // Ajustes de la version suelta, solo si la instalada aun no tiene. El original no se toca.
  ImportFrom(ExtractFileDir(RunningExe));
  ImportFrom(ExtractFileDir(StartupExe));
  ImportFrom(ExpandConstant('{src}'));
  // Si ya arrancaba con Windows, que arranque la instalada
  if StartupExe <> '' then
    RegWriteStringValue(HKCU, RunKey, 'NoBlackZone', '"' + ExpandConstant('{app}\NoBlackZone.exe') + '" --bandeja');
end;

// Actualizacion desde la propia aplicacion (/ABRIR=1): vuelve a abrirla al acabar, tambien si la instalacion falla
procedure DeinitializeSetup;
var
  Exe: String;
  Code: Integer;
begin
  if ExpandConstant('{param:ABRIR|0}') <> '1' then exit;
  Exe := ExpandConstant('{localappdata}\Programs\NoBlackZone\NoBlackZone.exe');
  if RegQueryStringValue(HKCU, 'Software\Microsoft\Windows\CurrentVersion\Uninstall\{6E0B7C52-3C1F-4B57-9A55-2B1C7B0E9D41}_is1', 'InstallLocation', Exe) then
    Exe := AddBackslash(Exe) + 'NoBlackZone.exe';
  if FileExists(Exe) and not CheckForMutexes(Mutex) then Exec(Exe, '', '', SW_SHOWNORMAL, ewNoWait, Code);
end;

function InitializeUninstall: Boolean;
begin
  Result := CloseApp;
end;

procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
begin
  if CurUninstallStep <> usPostUninstall then exit;
  if CompareText(StartupExe, ExpandConstant('{app}\NoBlackZone.exe')) = 0 then
    RegDeleteValue(HKCU, RunKey, 'NoBlackZone');
  if DirExists(SettingsDir) and (SuppressibleMsgBox(CustomMessage('RemoveSettings'), mbConfirmation, MB_YESNO or MB_DEFBUTTON2, IDNO) = IDYES) then
    DelTree(SettingsDir, True, True, True);
end;
