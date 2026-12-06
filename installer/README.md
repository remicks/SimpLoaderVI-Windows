# Installer appearance

Setup uses the app's Vice Nights surface palette, approved VI master and bundled Bowlby One wordmark, a sunset stripe, native readable page headings, and a cyan current-stage marker. Installation stays per-user and preserves the existing AppId, folders, shortcut choices, uninstall behavior and silent auto-update handoff. Welcome contains the installation details formerly shown on a separate information page; the GPL license page remains in production.

Rebuild the small generated assets with `./scripts/Build-Installer-Art.ps1`. The generator reads the existing VI/font assets and adds no fonts or external dependencies.

Build a normal installer through `scripts/Build-Release.ps1`. For safe visual inspection, compile this same script with Inno's `/DDesignPreview` plus explicit `/DPayloadDir` and `/DArtifactDir`. The output is `SimpLoaderVI-Installer-DesignPreview.exe`. This preview omits the license acceptance step, blocks Next on Ready and blocks PrepareToInstall; it cannot install or start the application. Its Finish preview button displays the actual finish-page controls without performing installation. Never distribute that binary as the installer. Normal builds do not define DesignPreview and keep the license and normal install/cancel behavior.

Native preview checks cover welcome, folder choice, shortcut options, review and simulated finish rendering. They do not exercise a real installation, uninstall, silent update, high contrast, or mixed-DPI/multiple-monitor setups.
