using System.IO;

using BizHawk.Bizware.Graphics;
using BizHawk.Emulation.Common;

namespace BizHawk.Emulation.Cores.Libretro
{
	// note: Not all Libretro cores implement savestates
	public partial class LibretroHost : IStatable
	{
		private byte[] _stateBuf = [ ];
		protected virtual bool AllowsVariableStateSize => false;

		public bool AvoidRewind => false;

		public void SaveStateBinary(BinaryWriter writer)
		{
			var len = checked((int)api.retro_serialize_size());
			if (len > _stateBuf.Length)
			{
				if (!AllowsVariableStateSize)
				{
					throw new InvalidOperationException("Core attempted to grow state size. This is not allowed per the libretro API.");
				}

				Array.Resize(ref _stateBuf, len);
			}

			using (new SavedOpenGLContext())
			{
				_openGLContext?.MakeContextCurrent();
				if (!api.retro_serialize(_stateBuf, len))
					throw new InvalidOperationException("The Libretro core could not save its state.");
			}
			writer.Write(len);
			writer.Write(_stateBuf, 0, len);

			// host variables
			writer.Write(Frame);
			writer.Write(LagCount);
			writer.Write(IsLagFrame);
		}

		public void LoadStateBinary(BinaryReader reader)
		{
			var len = reader.ReadInt32();
			if (len < 0 || (AllowsVariableStateSize && len > 256 * 1024 * 1024))
				throw new InvalidDataException("Invalid Libretro state size.");

			if (len > _stateBuf.Length)
			{
				if (!AllowsVariableStateSize)
					throw new InvalidDataException("State buffer size exceeded the core's maximum state size.");

				Array.Resize(ref _stateBuf, len);
			}

			var read = 0;
			while (read < len)
			{
				var count = reader.Read(_stateBuf, read, len - read);
				if (count == 0) throw new EndOfStreamException("Incomplete Libretro state.");
				read += count;
			}

			using (new SavedOpenGLContext())
			{
				_openGLContext?.MakeContextCurrent();
				if (!api.retro_unserialize(_stateBuf, len))
					throw new InvalidDataException("The Libretro core could not restore this state.");
			}

			// host variables
			Frame = reader.ReadInt32();
			LagCount = reader.ReadInt32();
			IsLagFrame = reader.ReadBoolean();
		}
	}
}
