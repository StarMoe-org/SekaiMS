using System;

namespace Sekai.Mysekai
{
	public sealed class MysekaiGateInvitationSelectionViewDataModel
	{
		public MysekaiItemModel InvitationItemModel { get; }

		public int[] GameCharacterUnitIdArray { get; }

		public int CharacterCount { get; }

		public int SelectedCharacterUnitId { get; private set; }

		public global::System.Action<int> OnDecide { get; }

		public MysekaiGateInvitationSelectionViewDataModel(MysekaiItemModel invitationItemModel, int[] gameCharacterUnitIdArray, int selectedCharacterUnitId, global::System.Action<int> onDecide)
		{
			InvitationItemModel = invitationItemModel;
			GameCharacterUnitIdArray = gameCharacterUnitIdArray;
			int num = gameCharacterUnitIdArray.Length;
			OnDecide = onDecide;
			CharacterCount = num;
			SelectedCharacterUnitId = selectedCharacterUnitId;
		}

		public void SetSelectedCharacterUnitId(int characterUnitId)
		{
			SelectedCharacterUnitId = characterUnitId;
		}

		public void InvokeOnDecide()
		{
			OnDecide?.Invoke(SelectedCharacterUnitId);
		}
	}
}
