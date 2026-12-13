using System;

namespace FUnit
{
	public static class MaterialUtilities
	{
		public static string RemoveInstanceFromMaterialName(string materialName)
		{
			int num = materialName.LastIndexOf(" (", global::System.StringComparison.OrdinalIgnoreCase);
			if ((uint)num >> 31 << 31 == 0)
			{
				return materialName.Substring(0, num);
			}
			return materialName;
		}
	}
}
