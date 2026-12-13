using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiGateSendInvitationCompletedDialog : global::Sekai.SubWindowDialog
	{
		private const string ITEM_INVITATION_CARD_NL = "item_invitationcard_nl";

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader _thumbnailLoader;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsCircleCharacterSDIcon _characterIcon;

		public void Setup(MysekaiGateSendInvitationCompletedViewDataModel viewDataModel)
		{
			_thumbnailLoader.LoadSync("mysekai/ui/mysekai_gate", "item_invitationcard_nl");
			_characterIcon.Setup(viewDataModel.GameCharacterUnitId);
			messageBodyText.SetText(viewDataModel.Description);
		}

		private void OnDestroy()
		{
			_thumbnailLoader.Unload();
		}
	}
}
