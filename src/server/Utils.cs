global using t_inlist = System.Collections.Generic.IReadOnlyList<
	LogicAPI.Server.Components.IInputPeg
>;
global using t_outlist = System.Collections.Generic.IReadOnlyList<
	LogicAPI.Server.Components.IOutputPeg
>;

namespace PixLogicWorldUtils.Server
{
	public class Utils
	{
		// Input
		public static ulong InputToByte(
			t_inlist Inputs,
			int size,
			int start = 0
		)
		{
			ulong tmp = 0;

			for (int i = start + size - 1; i >= start; i--)
			{
				tmp <<= 1;
				if (Inputs[i].On)
					tmp++;
			}
			return tmp;
		}

		// Output
		public static void ByteToOutput(
			t_outlist Outputs,
			ulong value,
			int size,
			int start = 0
		)
		{
			for (int i = start; i < start + size; i++)
			{
				if ((value & 1) > 0)
					Outputs[i].On = true;
				else
					Outputs[i].On = false;
				value >>= 1;
			}
		}

		public static void ResetOutput(t_outlist Outputs)
		{
			foreach (var Output in Outputs)
				Output.On = false;
		}

		// Bit Operation
		public static byte BitSwap(byte octet)
		{
			return (byte)(
				((octet & 0x0f) << 4) |
				((octet & 0xf0) >> 4)
			);
		}

		public static ulong UpperWidth(int width)
		{
			ulong div = (ulong)width / 8;
			ulong mod = width % 8 > 0 ? 1ul : 0ul;

			return div + mod;
		}

		public static ulong GetMask(int size)
		{
			if (size >= 64)
				return ulong.MaxValue;
			return (1ul << size) - 1;
		}
	}
}