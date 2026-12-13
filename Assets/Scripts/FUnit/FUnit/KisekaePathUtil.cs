using System;
using FUnit.PathUtilExtensions;

namespace FUnit
{
	public static class KisekaePathUtil
	{
		public static string GetCostumeSetDirectoryFromModelPath(string modelPath)
		{
			if (!string.IsNullOrWhiteSpace(modelPath))
			{
				string text = modelPath.FixSeparators();
				if (!text.StartsWith("Assets/FU/Game/Model/Kisekae", global::System.StringComparison.OrdinalIgnoreCase))
				{
					return "";
				}
				string text2 = PathUtil.GetRelativePath("Assets/FU/Game/Model/Kisekae", text);
				if (string.IsNullOrWhiteSpace(text2))
				{
					return "";
				}
				int num = text2.IndexOf('/');
				if (num != -1)
				{
					text2 = text2.Substring(0, num);
				}
				return "Assets/FU/Game/Model/Kisekae".AppendPath(text2);
			}
			return "";
		}
	}
}
