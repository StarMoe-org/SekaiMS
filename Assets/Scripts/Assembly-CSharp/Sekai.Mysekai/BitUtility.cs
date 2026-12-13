using System;

namespace Sekai.Mysekai
{
	public class BitUtility
	{
		public static bool HasFlag<T>(T value, T flag) where T : global::System.Enum
		{
			int num = global::System.Convert.ToInt32(value);
			return (global::System.Convert.ToInt32(flag) & ~num) == 0;
		}

		public static bool HasAnyFlag<T>(T value, T flag) where T : global::System.Enum
		{
			int num = global::System.Convert.ToInt32(value);
			return (global::System.Convert.ToInt32(flag) & num) > 0;
		}

		public static bool HasAnyFlag<T>(T value) where T : global::System.Enum
		{
			return global::System.Convert.ToInt32(value) > 0;
		}
	}
}
