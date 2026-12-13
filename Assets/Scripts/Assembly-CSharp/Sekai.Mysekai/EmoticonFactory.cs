using System;
using CP;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Sekai.Mysekai
{
	public static class EmoticonFactory
	{
		public static async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.IAvatarEmoticonView> CreateEmoticonAsync(string label)
		{
			IAvatarEmoticonView result;
			try
			{
				if (label != null)
				{
					global::UnityEngine.GameObject gameObject = await global::Sekai.AssetBundleUtility.LoadOrDownloadAsset_Old<global::UnityEngine.GameObject>("mysekai/effect/emoticon/" + label, label + ".prefab");
					if (gameObject == null)
					{
						global::CP.LogUtility.LogError("エモティコンを読み込めませんでした。アセット・マスタを確認してください label: " + label);
						result = null;
						return result;
					}
					result = global::CP.GameObjectUtility.Instantiate(gameObject.gameObject).GetComponent<IAvatarEmoticonView>();
					return result;
				}
			}
			catch (global::System.Exception arg)
			{
				global::CP.LogUtility.LogError($"エモティコンの生成に失敗しました。 label: {label} {arg}");
				result = null;
				return result;
			}
			global::CP.LogUtility.LogError("指定したエモティコンの名前がnullでした。マスタを確認してください");
			result = null;
			return result;
		}
	}
}
