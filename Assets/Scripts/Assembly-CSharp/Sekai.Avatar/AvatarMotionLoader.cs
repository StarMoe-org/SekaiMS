using System.Collections.Generic;
using System.IO;
using CP;
using UnityEngine;

namespace Sekai.Avatar
{
	public class AvatarMotionLoader
	{
		private global::System.Collections.Generic.Dictionary<string, global::Sekai.AssetBundleLoader> _motionAssetBundleMap;

		private global::System.Collections.Generic.Dictionary<string, global::Sekai.AssetBundleLoader> _loaderMap;

		public AvatarMotionLoader()
		{
			_motionAssetBundleMap = new global::System.Collections.Generic.Dictionary<string, global::Sekai.AssetBundleLoader>();
			_loaderMap = new global::System.Collections.Generic.Dictionary<string, global::Sekai.AssetBundleLoader>();
		}

		public global::Sekai.AssetBundleLoader LoadMotionAssetBundle(string assetBundleName)
		{
			global::Sekai.AssetBundleLoader assetBundleLoader;
			if (_loaderMap.ContainsKey(assetBundleName))
			{
				assetBundleLoader = null;
			}
			else
			{
				assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(assetBundleName);
				string[] allAssetNames = assetBundleLoader.AB.GetAllAssetNames();
				if (allAssetNames.Length >= 1)
				{
					long num = 0L;
					int num2 = 0;
					while (true)
					{
						string text = allAssetNames[(nint)num];
						if (text.EndsWith(".anim"))
						{
							string fileNameWithoutExtension = global::System.IO.Path.GetFileNameWithoutExtension(text);
							_motionAssetBundleMap.Add(fileNameWithoutExtension, assetBundleLoader);
						}
						if (num2 + 1 >= allAssetNames.Length)
						{
							break;
						}
						num = (uint)(num2 + 1);
						num2++;
					}
					_loaderMap.Add(assetBundleName, assetBundleLoader);
				}
				else
				{
					_loaderMap.Add(assetBundleName, assetBundleLoader);
				}
			}
			return assetBundleLoader;
		}

		public global::UnityEngine.AnimationClip LoadMotion(string resourceName)
		{
			if (_motionAssetBundleMap.ContainsKey(resourceName))
			{
				global::UnityEngine.AnimationClip animationClip = _motionAssetBundleMap[resourceName].LoadResource<global::UnityEngine.AnimationClip>(resourceName);
				return (!(animationClip == null)) ? animationClip : null;
			}
			return null;
		}

		public void Dispose()
		{
			foreach (global::Sekai.AssetBundleLoader value in _loaderMap.Values)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeImmediate(value.BundleName, unloadLoadedAssets: true);
			}
			_loaderMap.Clear();
			_motionAssetBundleMap.Clear();
			_motionAssetBundleMap = null;
			_loaderMap = null;
		}
	}
}
