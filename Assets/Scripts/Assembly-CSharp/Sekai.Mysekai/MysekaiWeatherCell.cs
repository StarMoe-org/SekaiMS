using CP;
using Sekai.ApiData;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiWeatherCell : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _weatherIcon;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _cover;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _weatherLabel;

		private global::Sekai.ApiData.MasterMysekaiPhenomena _phenomena;

		public void Setup(global::Sekai.ApiData.MysekaiPhenomenaSchedule phenomenaSchedule)
		{
			SetWeatherIcon(phenomenaSchedule);
			SetIconName();
		}

		public void SetCover(bool isCover)
		{
			_cover.SetActive(isCover);
		}

		internal void SetWeatherIcon(global::Sekai.ApiData.MysekaiPhenomenaSchedule phenomenaSchedule)
		{
			_weatherIcon.gameObject.SetActive(value: true);
			_phenomena = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiPhenomena(phenomenaSchedule.mysekaiPhenomenaId);
			string text;
			string text2;
			if (_phenomena != null)
			{
				global::Sekai.AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle(global::Sekai.AssetBundleNames.GetMysekaiPhenomenaThumbnail(_phenomena.iconAssetbundleName));
				text = _phenomena.iconAssetbundleName;
				if (assetBundleLoader != null)
				{
					global::UnityEngine.Texture2D texture = assetBundleLoader.LoadResource<global::UnityEngine.Texture2D>(text);
					_weatherIcon.texture = texture;
					return;
				}
				text2 = "loader is null ";
			}
			else
			{
				text = phenomenaSchedule.mysekaiPhenomenaId.ToString();
				text2 = "phenomena is null ";
			}
			global::CP.LogUtility.LogError(text2 + text);
		}

		internal void SetIconName()
		{
			global::Sekai.ApiData.MasterMysekaiPhenomena phenomena = _phenomena;
			_weatherLabel.text = phenomena.name;
		}
	}
}
