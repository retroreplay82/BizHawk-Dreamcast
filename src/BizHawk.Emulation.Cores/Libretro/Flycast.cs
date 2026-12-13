using System.IO;

using BizHawk.Common;
using BizHawk.Emulation.Common;

namespace BizHawk.Emulation.Cores.Libretro
{
	[PortedCore(CoreName, "The Flycast contributors", portedUrl: "https://github.com/flyinghead/flycast", singleInstance: true)]
	public sealed class Flycast(CoreComm comm, string corePath) : LibretroHost(comm, corePath)
	{
		public const string CoreName = "Flycast";
		public override string SystemId => VSystemID.Raw.Dreamcast;
		protected override bool AllowsVariableStateSize => true;

		protected override int JoypadPortCount => 2;
		protected override bool ReadHardwareFrames => true;
		protected override bool UnloadLibraryOnDispose => true;

		public static string LibraryFileName => OSTailoredCode.IsUnixHost ? "flycast_libretro.so" : "flycast_libretro.dll";

		public static Flycast OpenDisc(CoreComm comm, string coreDirectory, string discPath)
		{
			var corePath = Path.Combine(coreDirectory, LibraryFileName);
			if (!File.Exists(corePath))
			{
				throw new FileNotFoundException($"Place the Flycast Libretro core at {corePath} to open Dreamcast discs.", corePath);
			}

			var core = new Flycast(comm, corePath);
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
	}
}
