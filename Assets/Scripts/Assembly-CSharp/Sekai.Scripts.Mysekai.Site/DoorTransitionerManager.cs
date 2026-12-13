using CP;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai.Scripts.Mysekai.Site
{
	public class DoorTransitionerManager
	{
		private const string SITE_TRANSITIONER_NORMAL = "SiteTransitionerNormal";

		private static DoorTransitioner transitioner;

		public static bool IsInitialized { get; private set; }

		public static async global::Cysharp.Threading.Tasks.UniTask Init()
		{
			if (transitioner != null)
			{
				return;
			}
			global::Sekai.AssetBundleLoader assetBundleLoader = await global::Sekai.AssetBundleUtility.LoadOrDownload_Old("mysekai/mysekai_house_transition");
			if (assetBundleLoader != null)
			{
				global::UnityEngine.GameObject gameObject = assetBundleLoader.LoadResource<global::UnityEngine.GameObject>("SiteTransitionerNormal");
				if (gameObject == null)
				{
					global::CP.LogUtility.OnError("Failed to load asset bundle: SiteTransitionerNormal");
					return;
				}
				transitioner = global::CP.GameObjectUtility.Instantiate<DoorTransitioner>(gameObject, global::Sekai.ScreenManager.Instance.GetLayerObject(global::Sekai.DisplayLayerType.Layer_ScreenEffect).transform);
				IsInitialized = true;
			}
			else
			{
				global::CP.LogUtility.OnError("Failed to load asset bundle.");
			}
		}

		public static DoorTransitioner GetTransitioner()
		{
			return transitioner;
		}

		public static void Dispose()
		{
			IsInitialized = false;
		}
	}
}
