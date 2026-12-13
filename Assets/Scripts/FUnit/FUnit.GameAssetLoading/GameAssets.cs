using System;
using System.Collections.Generic;
using System.IO;
using FUnit.PathUtilExtensions;
using UnityEngine;

namespace FUnit.GameAssetLoading
{
	public static class GameAssets
	{
		private static global::System.Collections.Generic.List<global::FUnit.GameAssetLoading.GameAssetMap> assetMaps;

		public static void AddAssetMap(GameAssetMap newMap)
		{
			if (!(newMap == null))
			{
				global::System.Collections.Generic.List<global::FUnit.GameAssetLoading.GameAssetMap> list = assetMaps;
				if (list == null)
				{
					assetMaps = new global::System.Collections.Generic.List<global::FUnit.GameAssetLoading.GameAssetMap>();
					list = assetMaps;
				}
				if (!list.Contains(newMap))
				{
					assetMaps.Add(newMap);
				}
			}
		}

		public static void RemoveAssetMap(GameAssetMap mapToRemove)
		{
			assetMaps?.Remove(mapToRemove);
		}

		public static T Load<T>(string path) where T : UnityEngine.Object
		{
			if (string.IsNullOrWhiteSpace(path))
			{
				return null;
			}
			string path2 = (global::System.IO.Path.IsPathRooted(path) ? path.ToAssetPath() : path);
			T val = LoadFromAssetMap(path2);
			if (val != null)
			{
				return val;
			}
			val = global::UnityEngine.Resources.Load<T>(path2);
			if (val != null)
			{
				return val;
			}
			if (path2.ContainsResourcePath())
			{
				string path3 = path2.ToResourcePath();
				val = LoadFromAssetMap(path3);
				if (val != null)
				{
					return val;
				}
				val = global::UnityEngine.Resources.Load<T>(path3);
				if (!(val != null))
				{
					return null;
				}
				return val;
			}
			return null;
			static T LoadFromAssetMap(string key)
			{
				global::System.Collections.Generic.List<global::FUnit.GameAssetLoading.GameAssetMap> list = assetMaps;
				T val2;
				if (list != null)
				{
					using global::System.Collections.Generic.List<global::FUnit.GameAssetLoading.GameAssetMap>.Enumerator enumerator = list.GetEnumerator();
					do
					{
						if (!enumerator.MoveNext())
						{
							val2 = null;
							break;
						}
						val2 = enumerator.Current.FindAsset(key) as T;
						if (val2 is not null)
						{
							if (val2 is null)
							{
								throw new global::System.InvalidCastException();
							}
						}
						else
						{
							val2 = null;
						}
					}
					while (!(val2 != null));
				}
				else
				{
					val2 = null;
				}
				return val2;
			}
		}
	}
}
