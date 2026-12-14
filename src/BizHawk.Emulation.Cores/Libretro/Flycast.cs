using System.Collections.Generic;
using System.ComponentModel;
using System.IO;

using BizHawk.Common;
using BizHawk.Emulation.Common;

namespace BizHawk.Emulation.Cores.Libretro
{
	[PortedCore(CoreName, "The Flycast contributors", portedUrl: "https://github.com/flyinghead/flycast", singleInstance: true)]
	public sealed class Flycast : LibretroHost, ISettable<object, Flycast.SyncSettings>
	{
		public const string CoreName = "Flycast";
		private SyncSettings _syncSettings;

		public Flycast(CoreComm comm, string corePath) : this(comm, corePath, new()) {}

		private Flycast(CoreComm comm, string corePath, SyncSettings syncSettings)
			: base(comm, corePath, syncSettings.ToCoreOptions())
			=> _syncSettings = syncSettings;

		public override string SystemId => VSystemID.Raw.Dreamcast;
		protected override bool AllowsVariableStateSize => true;

		protected override int JoypadPortCount => 2;
		// Flycast initializes expansion devices only after all four controller ports have been assigned.
		protected override int ControllerPortCount => _syncSettings.EnableVmu ? 4 : JoypadPortCount;
		protected override bool ReadHardwareFrames => true;
		protected override bool UnloadLibraryOnDispose => true;

		public static string LibraryFileName => OSTailoredCode.IsUnixHost ? "flycast_libretro.so" : "flycast_libretro.dll";

		public static Flycast OpenDisc(CoreComm comm, string coreDirectory, string discPath, SyncSettings syncSettings = null)
		{
			var corePath = Path.Combine(coreDirectory, LibraryFileName);
			if (!File.Exists(corePath))
			{
				throw new FileNotFoundException($"Place the Flycast Libretro core at {corePath} to open Dreamcast discs.", corePath);
			}

			var core = new Flycast(comm, corePath, syncSettings ?? new());
			try
			{
				if (!string.Equals(core.Description.LibraryName, CoreName, StringComparison.OrdinalIgnoreCase))
				{
					throw new InvalidOperationException($"{corePath} does not identify itself as Flycast.");
				}

				if (!core.LoadPath(discPath))
				{
					throw new InvalidOperationException($"Flycast could not open {Path.GetFileName(discPath)}. For GDI images, keep all track files alongside the descriptor.");
				}

				return core;
			}
			catch
			{
				core.Dispose();
				throw;
			}
		}

		public object GetSettings() => null;

		public PutSettingsDirtyBits PutSettings(object settings) => PutSettingsDirtyBits.None;

		public SyncSettings GetSyncSettings() => _syncSettings with { };

		public PutSettingsDirtyBits PutSyncSettings(SyncSettings settings)
		{
			if (_syncSettings == settings) return PutSettingsDirtyBits.None;
			_syncSettings = settings with { };
			return PutSettingsDirtyBits.RebootCore;
		}

		public enum ConsoleRegion { Japan, USA, Europe, Default }

		public enum VideoCable { Composite, RGB, VGA }

		public sealed record class SyncSettings
		{
			[DisplayName("Console region")]
			[DefaultValue(ConsoleRegion.USA)]
			public ConsoleRegion Region { get; set; } = ConsoleRegion.USA;

			[DisplayName("Video cable")]
			[DefaultValue(VideoCable.Composite)]
			public VideoCable Cable { get; set; }

			[DisplayName("Force built-in firmware emulation")]
			[DefaultValue(false)]
			public bool ForceHleBios { get; set; }

			[DisplayName("Emulate audio DSP")]
			[DefaultValue(true)]
			public bool EnableDsp { get; set; } = true;

			[DisplayName("Virtual memory cards (VMUs)")]
			[Description("Connect virtual memory cards for in-game saves. Changing this setting requires a reboot.")]
			[DefaultValue(true)]
			public bool EnableVmu { get; set; } = true;

			[DisplayName("Threaded rendering")]
			[Description("Run rendering on a separate thread. Changing this setting requires a reboot.")]
			[DefaultValue(false)]
			public bool ThreadedRendering { get; set; }

			[DisplayName("VBlank pacing")]
			[Description("With threaded rendering enabled, emulate one vertical blank per frontend frame, even when the game does not draw.")]
			[DefaultValue(false)]
			public bool VblankPacing { get; set; }

			internal Dictionary<string, string> ToCoreOptions() => new()
			{
				["reicast_region"] = Region.ToString(),
				["reicast_cable_type"] = Cable switch
				{
					VideoCable.Composite => "TV (Composite)",
					VideoCable.RGB => "TV (RGB)",
					_ => "VGA",
				},
				["reicast_hle_bios"] = Option(ForceHleBios),
				["reicast_enable_dsp"] = Option(EnableDsp),
				["reicast_device_port1_slot1"] = EnableVmu ? "VMU" : "None",
				["reicast_threaded_rendering"] = Option(ThreadedRendering),
				["reicast_vblank_pacing"] = Option(VblankPacing),
			};

			private static string Option(bool enabled) => enabled ? "enabled" : "disabled";
		}
	}
}
