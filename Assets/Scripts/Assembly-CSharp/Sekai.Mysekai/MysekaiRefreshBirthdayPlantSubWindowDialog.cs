using JetBrains.Annotations;
using Sekai.ApiData;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiRefreshBirthdayPlantSubWindowDialog : global::Sekai.SubWindowDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader _iconLoader;

		public void Setup([global::JetBrains.Annotations.NotNullAttribute] global::Sekai.ApiData.MasterBirthdayParty birthdayParty)
		{
			string mysekaiBirthdayPartyAssetBundleName = global::Sekai.AssetBundleNames.GetMysekaiBirthdayPartyAssetBundleName(birthdayParty.assetbundleName);
			_iconLoader.Load(mysekaiBirthdayPartyAssetBundleName, "icon_refresh.png");
		}

		protected override void CloseProcess()
		{
			base.CloseProcess();
			_iconLoader.Unload();
		}
	}
}
