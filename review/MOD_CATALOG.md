# Curated mod catalog provenance

Primary sources were read as documentation only. No third-party trainer or installer was executed and no code/artwork was copied. The application ships short original metadata in Services/ModCatalog.cs, not an executable remote feed.

| Project | Primary documentation | Scope and install decision |
|---|---|---|
| World Smith Trainer VI | https://github.com/worldsmithh/WorldSmithTrainerVI (README 3ef300802eb328749f4f6a2dbf54305106adacda) | Documents Darner, Victory-family, ReVIctory and native Larp. Existing built-in-target DLL installer retained with mandatory official release digest. CNF loader requirements remain external instructions. |
| Kerosene | https://github.com/ACDevkit/Kerosene (README 9ce3e47eaff3862f2813815b02ff8814d4d5c279) | Xbox 1.0.2.1; separate victory-darner and larp packages. Managed Darner/VIctory mods package only. Exact layout allowlisted; scripts excluded. |
| Menyoo-DX12 | https://github.com/joeplenty/menyoo-dx12 (README eefb6fd7131b6438d24a5f452f2d38d9c5b74295) | Candidate DX12 trainer, precise runner/build support requires review. dxgi.dll and menyooStuff beside actual host executable; proxy conflicts require manual setup. No firewall, security-zone or installer-script changes automated. |
| Chiev VI | https://github.com/Lechefdev/chiev-vi (README 4ed354c5661f45f388e31ace45f7543ed30b5a49) | Native Larp 1.1.8+ documented; other hosts have distinct integration requirements. Standalone downloads/instructions. |
| ScriptHook VI | https://github.com/modpapi/scripthook-vi (README 5075bcf683316c13f40d77a302592dc3c82bebc9) | Xbox 1.0.2.1 on documented Victory-based hosts. SDK/dependency rather than universal trainer. No remote shell-pipe installers executed. |
| ViceX | https://git.gtahub.st/Draco/ViceX-darner/releases | Standalone EXE; former app-managed ZIP install/delete UI removed by request. Existing user files remain untouched. Antivirus-bypass advice is not adopted. |

Kerosene v0.9.1-alpha release metadata supplied a SHA-256 digest for Kerosene-0.9.1-alpha-victory-darner.zip. Its archive inventory was inspected without executing it: ViceHook.dll, Kerosene.asi and Kerosene/ under mods/, plus documentation. The managed extractor accepts exactly those payload names and rejects unexpected mods-root entries. Release URL and digest are checked afresh at installation, with bounded extraction, a verified before-install snapshot and staged folder swap. Changes in packaging fail closed.

Other catalog/feed entries were excluded when they were developer/platform tools, lacked primary compatibility evidence, or required unsafe generic installation assumptions. No local game compatibility/performance testing has been claimed. Packages and hashes published from one release account do not protect against compromise of that account.

## v3.1.4 guidance additions

- MFG Unlocker: https://github.com/dashdogy/MFG-Unlocker; current README blob `86de20befe31ec5415ccdd0206d5fcfa5cacb05c` read December 8, 2026. DLSS MFG requires NVIDIA/game integration; experimental standalone XeMFG also mentions AMD/Intel. Neither statement proves this user's game/runner compatibility. Existing Darner switches do not install the DLL. The catalog only opens official HTTPS instructions/releases; no proxy DLL replacement or generic managed installer is added.
- Vice Mods VI: retired in SimpLoaderVI v4.1.6. The inert entry remains searchable but has no publisher link, download, or installer action. Existing files are untouched.

Only original short metadata was added. No source, artwork or mod binary was copied. New descriptions use English fallback pending human translation review.

### Menyoo-DX12 release lookup

Discover mods can explicitly check the official stable solo Trainer release. It does not read or inspect a game directory, identify an installed version, download a package, run a script, or change the installation. The official [v4.3.1 release](https://github.com/joeplenty/menyoo-dx12/releases/tag/v4.3.1) and [installer guide](https://github.com/joeplenty/menyoo-dx12/blob/v4.3.1/docs/INSTALL.md) document separate Trainer/Online distributions and host-dependent DLL layouts. A catalog runner/Mods folder does not establish the owning host executable, mode, or provenance of any installed proxy. A native updater would need an explicitly registered supported host and install mode, checksum-pinned package inventory and byte-level ownership of prior exact files, plus a tested migration path that preserves settings/plugins and never changes loader or firewall behavior.
