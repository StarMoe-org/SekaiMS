namespace Sekai.Mysekai
{
	public class DebugCharacterSpawnEventData : MysekaiEventDataBase
	{
		public int CharacterId { get; private set; }

		public EditActionType ActionType { get; }

		public DebugCharacterSpawnEventData(int characterId, EditActionType type)
			: base(MysekaiEventType.DebugCharacterSpawn)
		{
			CharacterId = characterId;
			ActionType = type;
		}
	}
}
