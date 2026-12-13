using FUnit.PathUtilExtensions;
using UnityEngine;

namespace FUnit
{
	public static class ProjectPaths
	{
		private static string[] textureFilePatterns;

		private static string[] textureFileExtensions;

		public static string[] GetTextureFileExtensions()
		{
			string[] array = textureFileExtensions;
			if (array == null || array.Length == 0)
			{
				textureFileExtensions = new string[7] { ".tga", ".psd", ".png", ".bmp", ".dxt", ".jpg", ".gif" };
				array = textureFileExtensions;
			}
			return array;
		}

		public static string[] GetTextureFilePatterns()
		{
			string[] array = textureFilePatterns;
			if (array == null || array.Length == 0)
			{
				string[] array2 = GetTextureFileExtensions();
				int num = array2.Length;
				textureFilePatterns = new string[num];
				if (num < 1)
				{
					return textureFilePatterns;
				}
				long num2 = 0L;
				while (true)
				{
					string text = array2[(nint)num2];
					textureFilePatterns[(nint)num2] = "*" + text;
					if ((uint)num == num2 + 1L)
					{
						break;
					}
					num2++;
				}
				return textureFilePatterns;
			}
			return textureFilePatterns;
		}

		public static string GetGameSystemDirectory()
		{
			return "Assets/FU/Game".ToSystemPath();
		}

		public static string GetGameSystemPath(string childPath)
		{
			return GetGameSystemDirectory().AppendPath(childPath);
		}

		public static string GetCharaModelDirectory()
		{
			return "Assets/FU/Game".AppendPath("Model/Chara");
		}

		public static string GetCharaModelSystemDirectory()
		{
			return global::UnityEngine.Application.dataPath.AppendPath(GetCharaModelDirectory());
		}
	}
}
