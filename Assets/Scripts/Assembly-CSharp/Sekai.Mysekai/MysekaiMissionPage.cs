using System;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	[global::System.SerializableAttribute]
	public class MysekaiMissionPage : global::System.IDisposable
	{
		public MysekaiMissionView mysekaiMissionView;

		public global::Sekai.UI.CustomButton missionListButton;

		public global::Sekai.UI.CustomButton bulkReceiveButton;

		public global::UnityEngine.RectTransform rootTransform;

		public global::UnityEngine.RectTransform stampRoot;

		public void Setup()
		{
			global::Sekai.AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle("mysekai/ui_anim/mysekai_mission_complete_stamp");
			string formatMessage;
			object[] args;
			if (assetBundleLoader != null)
			{
				global::UnityEngine.GameObject gameObject = assetBundleLoader.LoadResource<global::UnityEngine.GameObject>("fx_mysekai_mission_complete_stamp");
				if (!(gameObject == null))
				{
					global::CP.GameObjectUtility.Instantiate(gameObject, stampRoot.transform);
					return;
				}
				formatMessage = $"prefabのロードに失敗しました。{gameObject}";
				args = global::System.Array.Empty<object>();
			}
			else
			{
				args = global::System.Array.Empty<object>();
				formatMessage = "AssetBundle:mysekai/ui_anim/mysekai_mission_complete_stampのロードに失敗しました。";
			}
			global::CP.LogUtility.LogError(formatMessage, args);
		}

		public void SetX(float x)
		{
			global::UnityEngine.RectTransform rectTransform = rootTransform;
			global::UnityEngine.Vector2 anchoredPosition = rectTransform.anchoredPosition;
			rectTransform.anchoredPosition = new global::UnityEngine.Vector2
			{
				x = x,
				y = anchoredPosition.y
			};
		}

		public void Dispose()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeImmediate("mysekai/ui_anim/mysekai_mission_complete_stamp");
			mysekaiMissionView.Dispose();
			global::CP.GameObjectUtility.DestroyInTransform(stampRoot);
		}
	}
}
