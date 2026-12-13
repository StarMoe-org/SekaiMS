using System;
using System.Collections.Generic;

namespace FUnit
{
	public class CostumeNameComparer : global::System.Collections.Generic.Comparer<string>
	{
		public static readonly string[] PriorityNames = new string[2] { "default", "common" };

		private readonly global::System.StringComparer defaultComparer = global::System.StringComparer.OrdinalIgnoreCase;

		public override int Compare(string x, string y)
		{
			string[] priorityNames = PriorityNames;
			if (priorityNames.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					string b = priorityNames[(nint)num];
					if (string.Equals(x, b, global::System.StringComparison.OrdinalIgnoreCase))
					{
						break;
					}
					if (!string.Equals(y, b, global::System.StringComparison.OrdinalIgnoreCase))
					{
						if (num + 1L < priorityNames.Length)
						{
							num++;
							continue;
						}
						return defaultComparer.Compare(x, y);
					}
					return 1;
				}
				return -1;
			}
			return defaultComparer.Compare(x, y);
		}
	}
}
