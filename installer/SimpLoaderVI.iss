#if Ver < EncodeVer(6, 7, 0)
  #error Inno Setup 6.7 or later is required
#endif
#ifndef AppVersion
  #define AppVersion "2.2.20"
#endif
#ifndef PayloadDir
  #error PayloadDir must point to the verified self-contained publish directory
#endif
#ifndef ArtifactDir
  #define ArtifactDir "..\build\release"
#endif

[Setup]
AppId={{61A74670-915D-47F0-94CC-A2AA03670C7E}
AppName=SimpLoaderVI
AppVersion={#AppVersion}
AppPublisher=remicks
AppPublisherURL=https://github.com/remicks/SimpLoaderVI-Windows
DefaultDirName={localappdata}\Programs\SimpLoaderVI
DefaultGroupName=SimpLoaderVI
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0.17763
OutputDir={#ArtifactDir}
OutputBaseFilename=SimpLoaderVI-v{#AppVersion}-Setup-win-x64
SetupIconFile=..\src\SimpLoaderVI\assets\simp-loader-vi.ico
UninstallDisplayIcon={app}\SimpLoaderVI.exe
Compression=lzma2
SolidCompression=yes
WizardStyle=modern dark windows11 includetitlebar
WizardBackColor=#120822
WizardImageBackColor=#1B0F2E
WizardSmallImageFile=..\src\SimpLoaderVI\assets\simp-loader-vi-tray.png
WizardSizePercent=115,150
DisableWelcomePage=no
DisableDirPage=no
DisableProgramGroupPage=yes
DisableReadyPage=no
CloseApplications=yes
RestartApplications=no
UninstallDisplayName=SimpLoaderVI
VersionInfoVersion={#AppVersion}
VersionInfoDescription=SimpLoaderVI Setup
LicenseFile=..\LICENSE
InfoBeforeFile=ReleaseInfo.txt

[Tasks]
Name: desktopicon; Description: "Create a &desktop shortcut"; GroupDescription: "Your preferences:"; Flags: unchecked
Name: startmenu; Description: "Add SimpLoaderVI to the &Start Menu"; GroupDescription: "Your preferences:"

[Files]
Source: "{#PayloadDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "..\src\SimpLoaderVI\assets\simp-loader-vi-tray.png"; Flags: dontcopy

[Icons]
Name: "{userdesktop}\SimpLoaderVI"; Filename: "{app}\SimpLoaderVI.exe"; WorkingDir: "{app}"; Tasks: desktopicon
Name: "{userprograms}\SimpLoaderVI"; Filename: "{app}\SimpLoaderVI.exe"; WorkingDir: "{app}"; Tasks: startmenu

[Registry]
; "Start SimpLoaderVI with Windows" (Settings) writes this value; uninstalling removes it. Nothing is written at install.
Root: HKCU; Subkey: "Software\Microsoft\Windows\CurrentVersion\Run"; ValueType: none; ValueName: "SimpLoaderVI"; Flags: uninsdeletevalue dontcreatekey

[Run]
Filename: "{app}\SimpLoaderVI.exe"; Description: "Open SimpLoaderVI"; WorkingDir: "{app}"; Flags: nowait postinstall skipifsilent unchecked
; The in-app updater runs Setup with /VERYSILENT /AUTOUPDATE: start the app again once the files are in place.
Filename: "{app}\SimpLoaderVI.exe"; Parameters: "--after-update"; WorkingDir: "{app}"; Flags: nowait; Check: IsAutoUpdate

[Messages]
WelcomeLabel1=Welcome to SimpLoaderVI
WelcomeLabel2=Your local loaders. Your settings. Your style.%n%nSetup installs SimpLoaderVI for your Windows account, with the .NET runtime included.%n%nChoose your install folder and shortcuts, then review before installing.%n%nClose SimpLoaderVI from its tray menu before updating.
FinishedHeadingLabel=SimpLoaderVI is ready
FinishedLabel=Installation is complete.%n%nYour saved settings, loader entries and game data are preserved. You can change the theme and tray behavior in Settings.

[Code]
var
  Rail: TPanel;
  Steps: array[0..3] of TNewStaticText;

// True when the in-app updater started Setup (/AUTOUPDATE): the app is started again after a silent install.
function IsAutoUpdate: Boolean;
var
  I: Integer;
begin
  Result := False;
  for I := 1 to ParamCount do
    if CompareText(ParamStr(I), '/AUTOUPDATE') = 0 then
    begin
      Result := True;
      Exit;
    end;
end;

function RailText(const Caption: String; Top, Height, Size: Integer; Color: TColor): TNewStaticText;
begin
  Result := TNewStaticText.Create(WizardForm);
  Result.Parent := Rail;
  Result.SetBounds(ScaleX(18), ScaleY(Top), ScaleX(178), ScaleY(Height));
  Result.Caption := Caption;
  Result.Font.Name := 'Segoe UI';
  Result.Font.Size := Size;
  Result.Font.Color := Color;
  Result.WordWrap := True;
end;

procedure InitializeWizard;
var
  I, RailWidth, Count: Integer;
  OriginalLeft, OriginalWidth: array of Integer;
  Art: TBitmapImage;
begin
  RailWidth := ScaleX(214);
  { Preserve the native wizard's layout and keyboard navigation in its own column. }
  Count := WizardForm.ControlCount;
  SetArrayLength(OriginalLeft, Count);
  SetArrayLength(OriginalWidth, Count);
  for I := 0 to Count - 1 do begin
    OriginalLeft[I] := WizardForm.Controls[I].Left;
    OriginalWidth[I] := WizardForm.Controls[I].Width;
  end;
  WizardForm.ClientWidth := WizardForm.ClientWidth + RailWidth;
  for I := 0 to Count - 1 do begin
    WizardForm.Controls[I].Width := OriginalWidth[I];
    WizardForm.Controls[I].Left := OriginalLeft[I] + RailWidth;
  end;

  Rail := TPanel.Create(WizardForm);
  Rail.Parent := WizardForm;
  Rail.SetBounds(0, 0, RailWidth, WizardForm.ClientHeight);
  Rail.BevelOuter := bvNone;
  Rail.Color := $2E0F1B;
  ExtractTemporaryFile('simp-loader-vi-tray.png');
  Art := TBitmapImage.Create(WizardForm);
  Art.Parent := Rail;
  Art.BackColor := $2E0F1B;
  Art.SetBounds(ScaleX(38), ScaleY(25), ScaleX(138), ScaleY(138));
  Art.PngImage.LoadFromFile(ExpandConstant('{tmp}\simp-loader-vi-tray.png'));
  Art.Stretch := True;
  RailText('SimpLoaderVI', 180, 34, 18, $E6E22D);
  RailText('WINDOWS LAUNCHER', 216, 28, 9, $DCA7C9);
  Steps[0] := RailText('01   Welcome', 270, 30, 11, $FAF1FF);
  Steps[1] := RailText('02   Your preferences', 311, 30, 11, $DCA7C9);
  Steps[2] := RailText('03   Installation', 352, 30, 11, $DCA7C9);
  Steps[3] := RailText('04   Finished', 393, 30, 11, $DCA7C9);
  RailText('VICE NIGHTS' + #13#10 + 'Version {#AppVersion}', 459, 48, 9, $DCA7C9);
  WizardForm.WizardBitmapImage.Visible := False;
  WizardForm.WizardBitmapImage2.Visible := False;
  WizardForm.WelcomeLabel1.Left := ScaleX(24);
  WizardForm.WelcomeLabel1.Width := WizardForm.OuterNotebook.Width - ScaleX(48);
  WizardForm.WelcomeLabel2.Left := ScaleX(24);
  WizardForm.WelcomeLabel2.Width := WizardForm.WelcomeLabel1.Width;
  WizardForm.FinishedHeadingLabel.Left := ScaleX(24);
  WizardForm.FinishedHeadingLabel.Width := WizardForm.WelcomeLabel1.Width;
  WizardForm.FinishedLabel.Left := ScaleX(24);
  WizardForm.FinishedLabel.Width := WizardForm.WelcomeLabel1.Width;
end;

procedure CurPageChanged(CurPageID: Integer);
var
  Active, I: Integer;
begin
  Active := 1;
  if CurPageID = wpWelcome then Active := 0;
  if CurPageID = wpInstalling then Active := 2;
  if CurPageID = wpFinished then Active := 3;
  for I := 0 to 3 do begin
    if I = Active then begin
      Steps[I].Font.Color := $E6E22D;
      Steps[I].Font.Style := [fsBold];
    end else begin
      Steps[I].Font.Color := $DCA7C9;
      Steps[I].Font.Style := [];
    end;
  end;
end;
