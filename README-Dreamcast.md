# BizHawk Dreamcast Build 001

This experimental BizHawk fork loads Dreamcast discs through Flycast's Libretro core. It preserves the familiar EmuHawk workflow for input movies, save states, and video capture.

Retro Replay maintains the fork. Visit the [project hub](https://retro-replay.com/bizhawk-dreamcast/) for downloads and setup, and read the [launch announcement](https://retro-replay.com/bizhawk-dreamcast-flycast-longplays/) for the longplay workflow that led to the project.

## Run on Windows

1. Download and extract [Build 001 for Windows x64](https://retro-replay.com/wp-content/uploads/sites/7/bizhawk-dreamcast-preview/BizHawk-Dreamcast-Build-001-windows-x64.zip). Install the [BizHawk prerequisites](https://github.com/TASEmulators/BizHawk-Prereqs/releases) if needed.
2. Download the [Windows x64 Flycast Libretro core](https://buildbot.libretro.com/nightly/windows/x86_64/latest/flycast_libretro.dll.zip). Extract `flycast_libretro.dll` into `Libretro/Cores` beside the emulator's other folders.
3. Open `EmuHawk.exe` and choose **File > Open ROM**. Select a Dreamcast GDI, CUE, CDI, or CHD. Keep all track files beside the GDI or CUE.
4. Configure controls under **Config > Controllers**. On the default keyboard layout, Enter is Dreamcast Start, Z is Dreamcast A, and the arrow keys are the D-pad.

The default gamepad profile uses the first mapped gamepad's left stick for Dreamcast movement. In an existing profile, open **Config > Controllers > Analog Controls**, click **Bind!** for **Analog Left X** and move the stick sideways. Bind **Analog Left Y** by moving it up or down, then save.

If **Open ROM** shows **Choose File From Archive**, extract the entire disc first. Open the CUE or GDI from the extracted folder so Flycast can read every track.

Flycast can use its built-in BIOS for compatible games. If a title requires external firmware, put your own Dreamcast BIOS in `Libretro/System/flycast_libretro/dc`. Flycast manages its own VMU files.

## Build

From this checkout, use the .NET 10 SDK to run:

```powershell
dotnet build src/BizHawk.Client.EmuHawk/BizHawk.Client.EmuHawk.csproj -c Release
```

The build writes the Windows executable to `output/EmuHawk.exe`. Place the Flycast DLL there as described above. The [Flycast source](https://github.com/flyinghead/flycast) and the [Libretro Flycast documentation](https://docs.libretro.com/library/flycast/) cover the core and its firmware layout.

## Record a movie

Open the disc and choose **File > Movie > Record Movie**. Choose **Power-on (clean)** to start from boot or **SaveRAM + savestate** to start at your current position. Play normally, then choose **File > Movie > Stop Movie** to save the input log. Load the same disc image and use **File > Movie > Play Movie** to watch the `.bk2`.

The core reports nondeterministic emulation to BizHawk. Replay your recording before relying on it. Deterministic replay across different setups and TAStudio workflows still require validation.
