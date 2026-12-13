using System;
using System.IO;
using System.Text;
using UnityEngine;

namespace FUnit
{
	public static class PathUtil
	{
		public const global::System.StringComparison Comparison = global::System.StringComparison.OrdinalIgnoreCase;

		private const string AssetsDirectory = "Assets";

		public static string NormalizePath(string path)
		{
			string text = path.Trim();
			if (global::System.IO.Path.IsPathRooted(text))
			{
				text = global::System.IO.Path.GetFullPath(text);
			}
			return text.Replace('\\', '/');
		}

		public static string ToNativePath(string path)
		{
			return NormalizePath(path);
		}

		public static string CombinePath(string parent, string child)
		{
			return NormalizePath(global::System.IO.Path.Combine(parent, child));
		}

		public static string CombinePaths(params string[] paths)
		{
			if (paths != null)
			{
				int num = paths.Length;
				if (num == 0)
				{
					return "";
				}
				string text = paths[0];
				if (num != 1)
				{
					if (num < 2)
					{
						return NormalizePath(text);
					}
					long num2 = 5L;
					while (true)
					{
						text = global::System.IO.Path.Combine(text, paths[(nint)(num2 + -4L)]);
						if (num2 + -3L >= paths.Length)
						{
							break;
						}
						num2++;
					}
					return NormalizePath(text);
				}
				return NormalizePath(text);
			}
			return "";
		}

		public static string GetRelativePath(string parentPath, string fullPath)
		{
			string text = parentPath.Trim();
			string assetPath = fullPath.Trim();
			if (!text.EndsWith("\\") && !text.EndsWith("/"))
			{
				text += "/";
			}
			return new global::System.Uri(AssetPathToSystemPath(text)).MakeRelativeUri(new global::System.Uri(AssetPathToSystemPath(assetPath))).ToString().Replace('\\', '/');
		}

		public static string SystemPathToAssetPath(string systemPath)
		{
			return GetRelativePath(global::System.IO.Path.GetDirectoryName(global::UnityEngine.Application.dataPath), systemPath);
		}

		public static string AssetPathToSystemPath(string assetPath)
		{
			return CombinePath(global::System.IO.Path.GetDirectoryName(global::UnityEngine.Application.dataPath), (!assetPath.StartsWith("Assets", global::System.StringComparison.OrdinalIgnoreCase)) ? CombinePath("Assets", assetPath) : assetPath);
		}

		public static bool IsAssetPath(string path)
		{
			if (path != null)
			{
				if (path.Equals("Assets", global::System.StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
				return path.StartsWith("Assets", global::System.StringComparison.OrdinalIgnoreCase);
			}
			return false;
		}

		public static bool ContainsResourcePath(string path)
		{
			string[] array = path.Split("\\/".ToCharArray());
			int num = array.Length;
			if (num < 1)
			{
				return num > 0;
			}
			bool result = num > 0;
			uint num2 = (uint)num;
			long num3 = 0L;
			int num4;
			while (true)
			{
				if ((uint)num3 >= num2)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				if ("Resources" == null)
				{
					throw new global::System.NullReferenceException();
				}
				if ("Resources".Equals(array[(nint)num3], global::System.StringComparison.OrdinalIgnoreCase))
				{
					return result;
				}
				num4 = array.Length;
				if (num3 + 1L >= num4)
				{
					break;
				}
				long num5 = num3 + 1L;
				result = num3 + 1L < num4;
				num2 = (uint)num4;
				num3 = num5;
			}
			return num3 + 1L < num4;
		}

		public static string PathToResourcePath(string sourcePath)
		{
			string text = sourcePath.Replace('\\', '/').Trim();
			int num;
			int length;
			if (text.StartsWith("resources/", global::System.StringComparison.OrdinalIgnoreCase))
			{
				num = "resources/".Length;
				length = text.Length - num;
			}
			else
			{
				int num2 = text.IndexOf("/resources/", global::System.StringComparison.OrdinalIgnoreCase);
				if (num2 == -1)
				{
					return "";
				}
				int length2 = "/resources/".Length;
				int length3 = text.Length;
				num = length2 + num2;
				length = length3 - (length2 + num2);
			}
			return global::System.IO.Path.ChangeExtension(text.Substring(num, length), null);
		}

		public static string ReplacePathPart(string path, string oldPart, string newPart)
		{
			string[] array = path.Split("\\/".ToCharArray(), global::System.StringSplitOptions.None);
			if (array.Length != 0)
			{
				string text = GetPathSeparator(path);
				global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder();
				int num = array.Length;
				if (num >= 1)
				{
					string value = "";
					long num2 = 0L;
					int num3 = 0;
					while (true)
					{
						if ((uint)num3 >= (uint)num)
						{
							throw new global::System.IndexOutOfRangeException();
						}
						if (stringBuilder == null)
						{
							throw new global::System.NullReferenceException();
						}
						string text2 = array[(nint)num2];
						global::System.Text.StringBuilder stringBuilder2 = stringBuilder.Append(value);
						global::System.Text.StringBuilder stringBuilder3 = stringBuilder.Append((!text2.Equals(oldPart, global::System.StringComparison.OrdinalIgnoreCase)) ? text2 : newPart);
						num = array.Length;
						if (num3 + 1 >= num)
						{
							break;
						}
						num3++;
						num2++;
						value = text;
					}
				}
				return stringBuilder.ToString();
			}
			return "";
			static string GetPathSeparator(string text3)
			{
				int num4 = text3.IndexOf('\\');
				if ((uint)num4 >> 31 << 31 != 0)
				{
					return "/";
				}
				int num5 = text3.IndexOf('/');
				return (num5 >= num4 || num5 <= -1) ? "\\" : "/";
			}
		}

		public static string FixSeparators(string path)
		{
			return path.Replace('\\', '/');
		}
	}
}
