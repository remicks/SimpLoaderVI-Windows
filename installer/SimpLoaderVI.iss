#if Ver < EncodeVer(6, 7, 0)
  #error Inno Setup 6.7 or later is required
#endif
#ifndef AppVersion
  #define AppVersion "3.0.7"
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
#ifdef DesignPreview
OutputBaseFilename=SimpLoaderVI-Installer-DesignPreview
#else
OutputBaseFilename=SimpLoaderVI-v{#AppVersion}-Setup-win-x64
#endif
SetupIconFile=..\src\SimpLoaderVI\assets\simp-loader-vi.ico
UninstallDisplayIcon={app}\SimpLoaderVI.exe
Compression=lzma2
SolidCompression=yes
WizardStyle=modern dark windows11 includetitlebar hidebevels
WizardBackColor=#120822
WizardImageBackColor=#1B0F2E
WizardSmallImageFile=..\src\SimpLoaderVI\assets\simp-loader-vi-tray.png
WizardSizePercent=120,135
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
; Installation details are shown on Welcome and Ready rather than a redundant information page.

[Tasks]
Name: desktopicon; Description: "Create a &desktop shortcut"; GroupDescription: "Your preferences:"; Flags: unchecked
Name: startmenu; Description: "Add SimpLoaderVI to the &Start Menu"; GroupDescription: "Your preferences:"

[Files]
Source: "{#PayloadDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "..\src\SimpLoaderVI\assets\simp-loader-vi-tray.png"; Flags: dontcopy
Source: "assets\*.png"; Flags: dontcopy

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

[LangOptions]
DialogFontName=Segoe UI
DialogFontSize=10

[Messages]
WelcomeLabel1=Your setup.%nYour style.
WelcomeLabel2=Your loaders, runners and settings, together in one place.%n%nChoose your install folder and shortcuts. Everything needed to run SimpLoaderVI is included.
FinishedHeadingLabel=Ready when you are.
FinishedLabel=SimpLoaderVI is installed.%n%nYour settings, loader entries, saves and game files stay in place.%n%nMake it yours in Settings: themes, fonts, backgrounds and tray behavior.

[Code]
const
  Night = $220812;
  Surface = $2E0F1B;
  Raised = $431626;
  TextColor = $FAF1FF;
  Muted = $DCA7C9;
  Cyan = $F5F04F;
var
  Rail: TPanel;
  Steps: array[0..3] of TNewStaticText;
  StepDetails: array[0..3] of TNewStaticText;
  Markers: array[0..3] of TPanel;
  StepCards: array[0..3] of TPanel;
  Footer: TNewStaticText;

// Keep the existing silent updater handoff; visual changes never change installation behavior.
function IsAutoUpdate: Boolean;
var I: Integer;
begin
  Result := False;
  for I := 1 to ParamCount do
    if CompareText(ParamStr(I), '/AUTOUPDATE') = 0 then begin Result := True; Exit; end;
end;

function LabelAt(Parent: TWinControl; const Caption: String; X, Y, W, H, Size: Integer; Color: TColor): TNewStaticText;
begin
  Result := TNewStaticText.Create(WizardForm);
  Result.Parent := Parent;
  Result.AutoSize := False;
  Result.SetBounds(ScaleX(X), ScaleY(Y), ScaleX(W), ScaleY(H));
  Result.Caption := Caption;
  Result.Font.Name := 'Segoe UI';
  Result.Font.Size := Size;
  Result.Font.Color := Color;
  Result.StyleElements := [];
  Result.WordWrap := True;
  Result.ShowAccelChar := False;
  Result.Color := Surface;
end;

function ImageAt(Parent: TWinControl; const FileName: String; X, Y, W, H: Integer): TBitmapImage;
begin
  ExtractTemporaryFile(FileName);
  Result := TBitmapImage.Create(WizardForm);
  Result.Parent := Parent;
  Result.SetBounds(ScaleX(X), ScaleY(Y), ScaleX(W), ScaleY(H));
  Result.PngImage.LoadFromFile(ExpandConstant('{tmp}\') + FileName);
  Result.Stretch := True;
end;

#ifdef DesignPreview
procedure PreviewFinished(Sender: TObject);
var I: Integer;
begin
  // Paint the real finish-page controls without installing or creating a post-install launch action.
  WizardForm.FinishedLabel.Caption := SetupMessage(msgFinishedLabel);
  WizardForm.OuterNotebook.ActivePage := WizardForm.FinishedPage;
  WizardForm.RunList.Visible := False;
  WizardForm.NextButton.Enabled := False; WizardForm.BackButton.Enabled := False;
  for I := 0 to 3 do begin
    Markers[I].Visible := I = 3;
    StepCards[I].Color := Surface; Steps[I].Color := Surface; StepDetails[I].Color := Surface;
    Steps[I].Font.Color := Muted; Steps[I].Font.Style := [];
  end;
  StepCards[3].Color := Raised; Steps[3].Color := Raised; StepDetails[3].Color := Raised;
  Steps[3].Font.Color := Cyan; Steps[3].Font.Style := [fsBold];
end;
#endif

procedure InitializeWizard;
var
  I, RailWidth, Count, StageTop, CardHeight: Integer;
  OriginalLeft, OriginalWidth: array of Integer;
  Art, Backdrop, Stripe, Wordmark: TBitmapImage;
  BrandCaption, Feature: TNewStaticText;
  HeaderDelta: Integer;
#ifdef DesignPreview
  FinishPreview: TNewButton;
#endif
  Names, Details: array[0..3] of String;
begin
  WizardForm.Font.Name := 'Segoe UI';
  RailWidth := ScaleX(210);
  // Preserve the native controls' width, ordering, focus and keyboard navigation.
  Count := WizardForm.ControlCount;
  SetArrayLength(OriginalLeft, Count); SetArrayLength(OriginalWidth, Count);
  for I := 0 to Count - 1 do begin
    OriginalLeft[I] := WizardForm.Controls[I].Left;
    OriginalWidth[I] := WizardForm.Controls[I].Width;
  end;
  WizardForm.ClientWidth := WizardForm.ClientWidth + RailWidth;
  for I := 0 to Count - 1 do begin
    WizardForm.Controls[I].Width := OriginalWidth[I];
    WizardForm.Controls[I].Left := OriginalLeft[I] + RailWidth;
  end;
  Rail := TPanel.Create(WizardForm); Rail.Parent := WizardForm;
  Rail.SetBounds(0, 0, RailWidth, WizardForm.ClientHeight);
  Rail.BevelOuter := bvNone; Rail.Color := Surface; Rail.StyleElements := [];
  Backdrop := ImageAt(Rail, 'vice-rail.png', 0, 0, 210, 600);
  Backdrop.Height := Rail.Height;
  Art := ImageAt(Rail, 'simp-loader-vi-tray.png', 24, 28, 78, 78);
  Art.BackColor := Surface;
  Wordmark := ImageAt(Rail, 'brand-wordmark.png', 22, 119, 174, 27);
  Wordmark.BackColor := Surface;
  // Keep installer navigation as native, accessible text controls.
  BrandCaption := LabelAt(Rail, 'WINDOWS LAUNCHER', 24, 151, 170, 20, 8, Muted);
  StageTop := 206; CardHeight := 50;
  Names[0] := '01   Welcome'; Names[1] := '02   Preferences';
  Names[2] := '03   Review & install'; Names[3] := '04   Ready';
  Details[0] := 'Make yourself at home'; Details[1] := 'Folder and shortcuts';
  Details[2] := 'One final look'; Details[3] := 'All set to launch';
  for I := 0 to 3 do begin
    StepCards[I] := TPanel.Create(WizardForm); StepCards[I].Parent := Rail;
    StepCards[I].SetBounds(ScaleX(12), ScaleY(StageTop + I * 57), ScaleX(186), ScaleY(CardHeight));
    StepCards[I].BevelOuter := bvNone; StepCards[I].Color := Surface; StepCards[I].StyleElements := [];
    Markers[I] := TPanel.Create(WizardForm); Markers[I].Parent := StepCards[I];
    Markers[I].SetBounds(0, ScaleY(9), ScaleX(3), ScaleY(32));
    Markers[I].BevelOuter := bvNone; Markers[I].Color := Cyan; Markers[I].StyleElements := [];
    Steps[I] := LabelAt(StepCards[I], Names[I], 13, 6, 169, 20, 10, TextColor);
    StepDetails[I] := LabelAt(StepCards[I], Details[I], 13, 27, 169, 18, 8, Muted);
  end;
  Footer := LabelAt(Rail, 'VICE NIGHTS' + #13#10 + 'v{#AppVersion}  /  Windows x64', 24, 480, 170, 42, 8, Muted);
  Footer.Top := Rail.Height - Footer.Height - ScaleY(22);
  // On constrained displays, let the rail compact before its footer can collide with the steps.
  if Footer.Top < StepCards[3].Top + StepCards[3].Height + ScaleY(12) then begin
    for I := 0 to 3 do begin
      StepCards[I].Top := ScaleY(184 + I * 49);
      StepCards[I].Height := ScaleY(46);
      StepDetails[I].Top := ScaleY(25);
    end;
    Footer.Visible := Footer.Top >= StepCards[3].Top + StepCards[3].Height + ScaleY(8);
  end;
  Stripe := ImageAt(WizardForm, 'sunset-stripe.png', 0, 0, 1, 3);
  Stripe.Width := WizardForm.ClientWidth;
  Stripe.BringToFront;
  WizardForm.WizardBitmapImage.Visible := False;
  WizardForm.WizardBitmapImage2.Visible := False;
  WizardForm.WizardSmallBitmapImage.Visible := False;
  HeaderDelta := ScaleY(80) - WizardForm.MainPanel.Height;
  if HeaderDelta > 0 then begin
    WizardForm.MainPanel.Height := WizardForm.MainPanel.Height + HeaderDelta;
    WizardForm.InnerNotebook.Top := WizardForm.InnerNotebook.Top + HeaderDelta;
    WizardForm.InnerNotebook.Height := WizardForm.InnerNotebook.Height - HeaderDelta;
  end;
  WizardForm.PageNameLabel.SetBounds(ScaleX(24), ScaleY(10), WizardForm.MainPanel.Width - ScaleX(48), ScaleY(30));
  WizardForm.PageDescriptionLabel.SetBounds(ScaleX(24), ScaleY(44), WizardForm.PageNameLabel.Width, ScaleY(25));
  WizardForm.ReadyMemo.Color := Surface;
  WizardForm.ReadyMemo.Font.Color := TextColor;
  WizardForm.ReadyMemo.StyleElements := [seBorder];
  WizardForm.PageNameLabel.Font.Size := 16;
  WizardForm.PageNameLabel.Font.Color := TextColor;
  WizardForm.PageNameLabel.StyleElements := [];
  WizardForm.PageNameLabel.Color := Night;
  WizardForm.PageDescriptionLabel.Font.Color := Muted;
  WizardForm.PageDescriptionLabel.StyleElements := [];
  WizardForm.PageDescriptionLabel.Color := Night;
  WizardForm.WelcomeLabel1.SetBounds(ScaleX(30), ScaleY(24), WizardForm.OuterNotebook.Width - ScaleX(60), ScaleY(94));
  WizardForm.WelcomeLabel1.Font.Size := 25;
  WizardForm.WelcomeLabel1.Font.Color := TextColor;
  WizardForm.WelcomeLabel1.StyleElements := [];
  WizardForm.WelcomeLabel1.Color := Night;
  WizardForm.WelcomeLabel2.SetBounds(ScaleX(32), ScaleY(134), WizardForm.WelcomeLabel1.Width, ScaleY(108));
  WizardForm.WelcomeLabel2.Caption := SetupMessage(msgWelcomeLabel2);
  WizardForm.WelcomeLabel2.Font.Size := 11;
  WizardForm.WelcomeLabel2.Font.Color := Muted;
  WizardForm.WelcomeLabel2.StyleElements := [];
  WizardForm.WelcomeLabel2.Color := Night;
  Feature := LabelAt(WizardForm.WelcomePage, 'YOUR SPACE, YOUR RULES', 32, 273, 420, 20, 9, Cyan);
  Feature.Font.Style := [fsBold]; Feature.Color := Night;
  Feature := LabelAt(WizardForm.WelcomePage, 'Local loaders  /  Runners  /  Saves & mods', 32, 302, 440, 25, 11, TextColor); Feature.Color := Night;
  Feature := LabelAt(WizardForm.WelcomePage, 'Installs for your account. Your game files stay put.', 32, 341, 440, 38, 9, Muted); Feature.Color := Night;
  // Compact welcome text if the native page is shorter at an unusual font/DPI combination.
  if Feature.Top + Feature.Height > WizardForm.WelcomePage.ClientHeight - ScaleY(12) then begin
    Feature.Top := WizardForm.WelcomePage.ClientHeight - Feature.Height - ScaleY(12);
    Feature.Visible := Feature.Top >= ScaleY(329);
  end;
  WizardForm.FinishedHeadingLabel.SetBounds(ScaleX(30), ScaleY(28), WizardForm.WelcomeLabel1.Width, ScaleY(68));
  WizardForm.FinishedHeadingLabel.Font.Size := 24;
  WizardForm.FinishedHeadingLabel.Font.Color := TextColor;
  WizardForm.FinishedHeadingLabel.StyleElements := [];
  WizardForm.FinishedHeadingLabel.Color := Night;
  WizardForm.FinishedLabel.SetBounds(ScaleX(32), ScaleY(116), WizardForm.WelcomeLabel1.Width, ScaleY(155));
  WizardForm.FinishedLabel.Font.Size := 11;
  WizardForm.FinishedLabel.Font.Color := Muted;
  WizardForm.FinishedLabel.StyleElements := [];
  WizardForm.FinishedLabel.Color := Night;
  WizardForm.RunList.Left := ScaleX(32);
  WizardForm.RunList.Top := ScaleY(292);
  WizardForm.RunList.Width := WizardForm.WelcomeLabel1.Width;
#ifdef DesignPreview
  WizardForm.Caption := 'SimpLoaderVI - installer design preview (installation disabled)';
  FinishPreview := TNewButton.Create(WizardForm); FinishPreview.Parent := WizardForm;
  FinishPreview.SetBounds(RailWidth + ScaleX(20), WizardForm.NextButton.Top, ScaleX(116), WizardForm.NextButton.Height);
  FinishPreview.Caption := 'Finish preview'; FinishPreview.OnClick := @PreviewFinished;
#endif
end;

procedure CurPageChanged(CurPageID: Integer);
var Active, I: Integer;
begin
  Active := 1;
  if (CurPageID = wpWelcome) or (CurPageID = wpLicense) then Active := 0;
  if (CurPageID = wpReady) or (CurPageID = wpPreparing) or (CurPageID = wpInstalling) then Active := 2;
  if CurPageID = wpFinished then Active := 3;
  for I := 0 to 3 do begin
    Markers[I].Visible := I = Active;
    if I = Active then begin
      StepCards[I].Color := Raised; Steps[I].Color := Raised; StepDetails[I].Color := Raised; Steps[I].Font.Color := Cyan; Steps[I].Font.Style := [fsBold];
    end else begin
      StepCards[I].Color := Surface; Steps[I].Color := Surface; StepDetails[I].Color := Surface;
      Steps[I].Font.Color := Muted; Steps[I].Font.Style := [];
    end;
  end;
end;

#ifdef DesignPreview
procedure CancelButtonClick(CurPageID: Integer; var Cancel, Confirm: Boolean);
begin
  Cancel := True; Confirm := False;
end;
// Preview-only compiler guard. This binary cannot install, update, uninstall or start the app.
function ShouldSkipPage(PageID: Integer): Boolean;
begin
  Result := PageID = wpLicense;
end;
function NextButtonClick(CurPageID: Integer): Boolean;
begin
  Result := CurPageID <> wpReady;
end;
function PrepareToInstall(var NeedsRestart: Boolean): String;
begin
  Result := 'Design preview only. Installation is disabled.';
end;
#endif
