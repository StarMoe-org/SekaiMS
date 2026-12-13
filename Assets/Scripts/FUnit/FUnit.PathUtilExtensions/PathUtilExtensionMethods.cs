namespace FUnit.PathUtilExtensions
{
	public static class PathUtilExtensionMethods
	{
		public static string AppendPath(this string parent, string child)
		{
			return global::FUnit.PathUtil.CombinePath(parent, child);
		}

		public static string ToAssetPath(this string systemPath)
		{
			return global::FUnit.PathUtil.SystemPathToAssetPath(systemPath);
		}

		public static string ToSystemPath(this string assetPath)
		{
			return global::FUnit.PathUtil.AssetPathToSystemPath(assetPath);
		}

		public static bool IsAssetPath(this string path)
		{
			return global::FUnit.PathUtil.IsAssetPath(path);
		}

		public static bool ContainsResourcePath(this string path)
		{
			return global::FUnit.PathUtil.ContainsResourcePath(path);
		}

		public static string ToResourcePath(this string path)
		{
			return global::FUnit.PathUtil.PathToResourcePath(path);
		}

		public static string ReplacePathPart(this string path, string oldPart, string newPart)
		{
			return global::FUnit.PathUtil.ReplacePathPart(path, oldPart, newPart);
		}

		public static string ToNormalizedPath(this string path)
		{
			return global::FUnit.PathUtil.NormalizePath(path);
		}

		public static string FixSeparators(this string path)
		{
			return global::FUnit.PathUtil.FixSeparators(path);
		}
	}
}
