using Sekai.ApiData;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class BirthdaySiteMapTargetCell : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _logoImage;

		public void Setup(global::Sekai.ApiData.MasterBirthdayParty masterBirthdayParty)
		{
			string mysekaiBirthdayPartyAssetBundleName = global::Sekai.AssetBundleNames.GetMysekaiBirthdayPartyAssetBundleName(masterBirthdayParty.assetbundleName);
			_logoImage.sprite = global::Sekai.AssetBundleUtility.LoadAsset<global::UnityEngine.Sprite>(mysekaiBirthdayPartyAssetBundleName, "birthday_logo_s.png", disposeAssetBundle: true);
		}
	}
}
