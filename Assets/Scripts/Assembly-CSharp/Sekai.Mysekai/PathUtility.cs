using System.IO;
using UnityEngine;

namespace Sekai.Mysekai
{
	public static class PathUtility
	{
		public enum PathCombineType
		{
			AssetDataBase,
			File
		}

		private const string Slash = "/";

		private const string BackSlash = "\\";

		public static string NormalizePath(string path)
		{
			if (string.IsNullOrEmpty(path))
			{
				return path;
			}
			string text = path.Replace("\\", "/");
			while (text.Contains("//"))
			{
				text = text.Replace("//", "/");
			}
			return text;
		}

		public static string GetDirectoryName(PathCombineType pathCombineType, string path)
		{
			string text;
			if (string.IsNullOrEmpty(path))
			{
				global::UnityEngine.Debug.LogError("渡されたパスが空、またはnullです");
				text = string.Empty;
			}
			else
			{
				text = global::System.IO.Path.GetDirectoryName(path);
				switch (pathCombineType)
				{
				case PathCombineType.AssetDataBase:
					return text.Replace("\\", "/");
				default:
					global::UnityEngine.Debug.LogError($"適切でないPathCombineTypeです{pathCombineType}");
					text = string.Empty;
					break;
				case PathCombineType.File:
					break;
				}
			}
			return text;
		}

		public static string GetCombinePath(PathCombineType pathCombineType, string path1, string path2)
		{
			if (pathCombineType != PathCombineType.File && pathCombineType != PathCombineType.AssetDataBase)
			{
				global::UnityEngine.Debug.LogError($"適切でないPathCombineTypeです{pathCombineType}");
				return string.Empty;
			}
			return GetSlashCombinePath(new string[2] { path1, path2 });
		}

		public static string GetCombinePath(PathCombineType pathCombineType, string path1, string path2, string path3)
		{
			if (pathCombineType != PathCombineType.File && pathCombineType != PathCombineType.AssetDataBase)
			{
				global::UnityEngine.Debug.LogError($"適切でないPathCombineTypeです{pathCombineType}");
				return string.Empty;
			}
			return GetSlashCombinePath(new string[3] { path1, path2, path3 });
		}

		public static string GetCombinePath(PathCombineType pathCombineType, string path1, string path2, string path3, string path4)
		{
			if (pathCombineType != PathCombineType.File && pathCombineType != PathCombineType.AssetDataBase)
			{
				global::UnityEngine.Debug.LogError($"適切でないPathCombineTypeです{pathCombineType}");
				return string.Empty;
			}
			return GetSlashCombinePath(new string[4] { path1, path2, path3, path4 });
		}

		public static string GetCombinePath(PathCombineType pathCombineType, string path1, string path2, string path3, string path4, string path5)
		{
			if (pathCombineType != PathCombineType.File && pathCombineType != PathCombineType.AssetDataBase)
			{
				global::UnityEngine.Debug.LogError($"適切でないPathCombineTypeです{pathCombineType}");
				return string.Empty;
			}
			return GetSlashCombinePath(new string[5] { path1, path2, path3, path4, path5 });
		}

		public static string GetCombinePath(PathCombineType pathCombineType, string[] paths)
		{
			if (pathCombineType != PathCombineType.File && pathCombineType != PathCombineType.AssetDataBase)
			{
				global::UnityEngine.Debug.LogError($"適切でないPathCombineTypeです{pathCombineType}");
				return string.Empty;
			}
			return GetSlashCombinePath(paths);
		}

		private static string GetSlashCombinePath(string[] paths)
		{
			return global::System.IO.Path.Combine(paths).Replace("\\", "/");
		}

		private static string GetFileCombinePath(string[] paths)
		{
			return GetSlashCombinePath(paths);
		}
	}
}
