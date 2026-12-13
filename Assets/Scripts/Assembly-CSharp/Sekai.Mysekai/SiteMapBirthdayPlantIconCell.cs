using CP;
using Sekai.ApiData;
using Sekai.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Sekai.Mysekai
{
	public class SiteMapBirthdayPlantIconCell : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader _iconLoader;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.UI.Image _iconFrame;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UIPartsCircleCharacterSDIcon characterIcon;

		public void Setup(global::Sekai.ApiData.MasterBirthdayParty birthdayParty)
		{
			global::Sekai.MasterGameCharacterUnit masterGameCharacterUnit = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacterUnit(birthdayParty.gameCharacterUnitId);
			if (masterGameCharacterUnit == null)
			{
				return;
			}
			global::Sekai.MasterGameCharacter masterGameCharacter = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(masterGameCharacterUnit.gameCharacterId);
			if (masterGameCharacter != null)
			{
				_iconFrame.color = global::Sekai.ColorUtility.GetCharacterColor(masterGameCharacter.id);
				if (masterGameCharacter.UnitType == global::Sekai.UnitType.piapro)
				{
					masterGameCharacterUnit = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacterUnit(masterGameCharacter.id, global::Sekai.UnitType.piapro);
				}
				characterIcon.Setup(masterGameCharacterUnit.id);
				string mysekaiBirthdayPartyAssetBundleName = global::Sekai.AssetBundleNames.GetMysekaiBirthdayPartyAssetBundleName(birthdayParty.assetbundleName);
				_iconLoader.Load(mysekaiBirthdayPartyAssetBundleName, "icon_refresh.png");
			}
		}

		public void SetActive(bool isActive)
		{
			gameObject.SetActive(isActive);
		}
	}
}
