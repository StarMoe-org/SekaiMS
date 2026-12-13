namespace Sekai.Mysekai
{
	public sealed class MysekaiGateSendInvitationCompletedViewDataModel
	{
		public int GameCharacterUnitId { get; }

		public string Description { get; }

		public MysekaiGateSendInvitationCompletedViewDataModel(int gameCharacterUnitId)
		{
			global::Sekai.MasterGameCharacter masterGameCharacter = global::Sekai.CharacterUtility.GetMasterGameCharacter(global::Sekai.CharacterUtility.GetMasterCharacterId(gameCharacterUnitId));
			GameCharacterUnitId = gameCharacterUnitId;
			Description = string.Format(global::Sekai.WordingManager.Get("MSG_MYSEKAI_GATE_SEND_INVITATION_COMPLETED"), masterGameCharacter.FullName);
		}
	}
}
