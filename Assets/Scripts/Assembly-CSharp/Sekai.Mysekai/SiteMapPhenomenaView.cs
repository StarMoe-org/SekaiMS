using System;
using CP;
using Sekai.ApiData;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.Mysekai
{
	public class SiteMapPhenomenaView : global::UnityEngine.MonoBehaviour, global::System.IDisposable
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _siteMapPhenomenaIcon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _siteMapPhenomenaBackground;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _siteMapPhenomenaJPName;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _siteMapPhenomenaENName;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.HorizontalLayoutGroup _layoutGroup;

		private global::Sekai.AssetBundleLoader _assetBundleLoader;

		public void Setup()
		{
			_assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle("mysekai/site/sitemap/texture");
			global::UnityEngine.Sprite sprite = _assetBundleLoader.LoadResource<global::UnityEngine.Sprite>("bg_site_info");
			if (sprite == null)
			{
				global::CP.LogUtility.LogError("bg_site_infoのアイコンがassetbundleに存在しません。");
			}
			_siteMapPhenomenaBackground.sprite = sprite;
		}

		public void UpdatePhenomena(global::Sekai.ApiData.MasterMysekaiPhenomena currentPhenomena)
		{
			string iconAssetbundleName = currentPhenomena.iconAssetbundleName;
			global::UnityEngine.Sprite sprite = _assetBundleLoader.LoadResource<global::UnityEngine.Sprite>("icon_" + iconAssetbundleName);
			if (sprite == null)
			{
				global::CP.LogUtility.LogError(currentPhenomena.iconAssetbundleName + "のアイコンがassetbundleに存在しません。");
			}
			_siteMapPhenomenaIcon.sprite = sprite;
			UpdatePhenomenaJPName(currentPhenomena.name);
			UpdatePhenomenaENName(currentPhenomena.englishName);
			global::UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(_layoutGroup.GetComponent<global::UnityEngine.RectTransform>());
		}

		private void UpdatePhenomenaIcon(global::UnityEngine.Sprite phenomenaIcon)
		{
			_siteMapPhenomenaIcon.sprite = phenomenaIcon;
		}

		private void UpdatePhenomenaJPName(string phenomenaJPName)
		{
			_siteMapPhenomenaJPName.SetText(phenomenaJPName);
		}

		private void UpdatePhenomenaENName(string phenomenaENName)
		{
			_siteMapPhenomenaENName.SetText(phenomenaENName);
		}

		private void OnDestroy()
		{
			Dispose();
		}

		public void Dispose()
		{
			if (_assetBundleLoader != null)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeImmediate(_assetBundleLoader.AssetName, unloadLoadedAssets: true);
			}
		}
	}
}
