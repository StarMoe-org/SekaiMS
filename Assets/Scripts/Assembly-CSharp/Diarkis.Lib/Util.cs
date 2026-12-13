using System;

namespace Diarkis.Lib
{
	public class Util
	{
		public const int SERVER_OFFLINE = 2;

		public static int RandomInt(int min, int max)
		{
			return new global::System.Random().Next(max - min + 1) + min;
		}

		public static byte[] HexStringToBytes(string hex)
		{
			int length = hex.Length;
			if (length < 2)
			{
				return null;
			}
			if (length - (int)((uint)((length < 0) ? (length + 1) : length) >> 1 << 1) > 0)
			{
				return null;
			}
			byte[] array = new byte[(uint)length >> 1];
			int num = 0;
			long num2 = 0L;
			int num3 = 0;
			while (true)
			{
				array[(nint)num2] = global::System.Convert.ToByte(hex.Substring(num, 2), 16);
				if (num + 2 >= length)
				{
					break;
				}
				num += 2;
				num2 = (uint)(num3 + 1);
				num3++;
			}
			return array;
		}

		public static string BytesToHexString(byte[] bytes)
		{
			if (bytes != null)
			{
				if (bytes.Length == 0)
				{
					return string.Empty;
				}
				return global::System.BitConverter.ToString(bytes).Replace("-", "");
			}
			return string.Empty;
		}
	}
}
