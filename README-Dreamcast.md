# BizHawk Dreamcast Build 004

This experimental BizHawk fork loads Dreamcast discs through Flycast's Libretro core. It preserves the familiar EmuHawk workflow for input movies, save states, and video capture.

Retro Replay maintains the fork. Visit the [project hub](https://retro-replay.com/emulation/frontends/bizhawk-dreamcast/) for project details, and read the [launch announcement](https://retro-replay.com/bizhawk-dreamcast-flycast-longplays/) for the longplay workflow that led to the project.

## Run on Windows

Build 004 bundles the Flycast Libretro core in `Libretro/Cores`. No separate core download is required.

1. Download and extract [Build 004 for Windows x64](https://github.com/retroreplay82/BizHawk-Dreamcast/releases/download/build-004/BizHawk-Dreamcast-Build-004-windows-x64.zip). Install the [BizHawk prerequisites](https://github.com/TASEmulators/BizHawk-Prereqs/releases) if needed.
2. Open `EmuHawk.exe` and choose **File > Open ROM**. Select a Dreamcast GDI, CUE, CDI, or CHD. Keep all track files beside the GDI or CUE.
3. Configure controls under **Config > Controllers**. On the default keyboard layout, Enter is Dreamcast Start, Z is Dreamcast A, and the arrow keys are the D-pad.

The default gamepad profile uses the first mapped gamepad's left stick for Dreamcast movement. In an existing profile, open **Config > Controllers > Analog Controls**, click **Bind!** for **Analog Left X** and move the stick sideways. Bind **Analog Left Y** by moving it up or down, then save.

With a Dreamcast game loaded, open **Dreamcast > Settings** to configure Flycast. Threaded rendering is off by default. It can be enabled for games that run better with it. Reboot the core after changing a setting. Earlier movies use the rendering and memory card behavior of their original builds.

Player 1 has a virtual VMU for in-game saves by default. Flycast creates `Libretro/System/flycast_libretro/dc/vmu_save_A1.bin` when it connects the card. Back up that file to preserve your in-game progress when moving to a new folder. BizHawk save states are separate.

If **Open ROM** shows **Choose File From Archive**, extract the entire disc first. Open the CUE or GDI from the extracted folder so Flycast can read every track.

No Sega Dreamcast BIOS files are included. Flycast uses its built-in firmware emulation for compatible games. If a title requires external firmware, put a BIOS dump from your own Dreamcast in `Libretro/System/flycast_libretro/dc`. Flycast manages its own VMU files.

## Build

From this checkout, use the .NET 10 SDK to run:

```powershell
dotnet build src/BizHawk.Client.EmuHawk/BizHawk.Client.EmuHawk.csproj -c Release
```

The build writes the Windows executable to `output/EmuHawk.exe`. For a build from source, place the Flycast DLL in `output/Libretro/Cores`. The [Build 004 release](https://github.com/retroreplay82/BizHawk-Dreamcast/releases/tag/build-004) includes the corresponding source for the bundled Flycast core. See the [Libretro Flycast documentation](https://docs.libretro.com/library/flycast/) for the core and its firmware layout.

## Record a movie

Open the disc and choose **File > Movie > Record Movie**. Choose **Power-on (clean)** to start from boot or **SaveRAM + savestate** to start at your current position. Play normally, then choose **File > Movie > Stop Movie** to save the input log. Load the same disc image and use **File > Movie > Play Movie** to watch the `.bk2`.

The core reports nondeterministic emulation to BizHawk. Replay your recording before relying on it. Deterministic replay across different setups and TAStudio workflows still require validation.
