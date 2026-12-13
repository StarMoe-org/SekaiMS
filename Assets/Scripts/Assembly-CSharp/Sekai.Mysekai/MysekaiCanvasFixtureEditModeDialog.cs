using CP;
using Sekai.UI;
using UnityEngine;
using UnityEngine.Serialization;

namespace Sekai.Mysekai
{
	public class MysekaiCanvasFixtureEditModeDialog : global::Sekai.Common2ButtonDialog
	{
		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("_txtLabel")]
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _discriptionText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _memberText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsCardThumbnail _selectedMemberIcon;

		public void Setup(global::Sekai.CardThumbnailViewDataBase memberCard, int count)
		{
			global::Sekai.MasterCard masterCard = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(memberCard.CardId);
			global::Sekai.MasterGameCharacter masterGameCharacter = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterGameCharacter(masterCard.characterId);
			_discriptionText.text = global::Sekai.WordingManager.GetFormat("WORD_MEMBER_CANVAS_CRAFT_CONFIRM", count);
			_memberText.text = masterCard.prefix + "\n" + masterGameCharacter.FullName;
			_selectedMemberIcon.Setup(memberCard, null);
			_selectedMemberIcon.CardInfoView.SetActiveAttribute(active: false);
			_selectedMemberIcon.CardInfoView.SetActiveParamText(active: false);
			_selectedMemberIcon.CardInfoView.SetActiveRarity(active: false);
			_selectedMemberIcon.CardInfoView.SetActiveMasterLv(active: false);
		}
	}
}
