using System;
using System.Collections.Generic;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.Mysekai
{
	public class HarvestActionButton : MysekaiCustomButton
	{
		[global::UnityEngine.SerializeField]
		private HarvestButtonInteraction _harvestButtonInteraction;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.Graphic _coverImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _actionIcon;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _canvasGroup;

		private global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Texture> _toolIconCache = new global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Texture>();

		public HarvestButtonInteraction HarvestButtonInteraction => _harvestButtonInteraction;

		public bool IsLongTap => _harvestButtonInteraction.IsPress;

		public void SetActionButtonEnable(bool isEnable)
		{
			Button.interactable = isEnable;
		}

		public void SetCover(bool isShow)
		{
			_coverImage.gameObject.SetActive(isShow);
		}

		public async global::Cysharp.Threading.Tasks.UniTask UpdateToolIcon(global::Sekai.MysekaiSiteHarvestFixtureType materialType, global::System.Threading.CancellationToken ct)
		{
			string actionButtonSpriteName = GetActionButtonName(materialType);
			if (_toolIconCache.TryGetValue(actionButtonSpriteName, out var value))
			{
				_actionIcon.texture = value;
				return;
			}
			global::UnityEngine.Texture texture = await global::Sekai.AssetBundleUtility.LoadOrDownloadAsset_Old<global::UnityEngine.Texture>("mysekai/icon/action_icon/" + actionButtonSpriteName, actionButtonSpriteName, disposeAssetBundle: false, ct);
			if (texture == null)
			{
				global::CP.LogUtility.LogError(actionButtonSpriteName + "のロードに失敗しました。");
				return;
			}
			bool flag = _toolIconCache.ContainsKey(actionButtonSpriteName);
			global::System.Collections.Generic.Dictionary<string, global::UnityEngine.Texture> toolIconCache = _toolIconCache;
			string key = actionButtonSpriteName;
			if (flag)
			{
				toolIconCache[key] = texture;
			}
			else
			{
				toolIconCache.Add(key, texture);
			}
			_actionIcon.texture = texture;
		}

		public new void SetActive(bool isActive)
		{
			Button.interactable = isActive;
			_canvasGroup.alpha = ((!isActive) ? 0f : 1f);
		}

		private string GetActionButtonName(global::Sekai.MysekaiSiteHarvestFixtureType mysekaiSiteHarvestFixtureType)
		{
			if ((uint)mysekaiSiteHarvestFixtureType < 10u)
			{
				return mysekaiSiteHarvestFixtureType switch
				{
					global::Sekai.MysekaiSiteHarvestFixtureType.wood => "icon_action_tree_wh", 
					global::Sekai.MysekaiSiteHarvestFixtureType.mineral => "icon_action_rock_wh", 
					_ => "icon_action_lostitem_wh", 
				};
			}
			throw new global::System.ArgumentOutOfRangeException("mysekaiSiteHarvestFixtureType", mysekaiSiteHarvestFixtureType, null);
		}
	}
}
