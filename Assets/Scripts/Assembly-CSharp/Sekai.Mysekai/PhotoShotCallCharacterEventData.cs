namespace Sekai.Mysekai
{
	public class PhotoShotCallCharacterEventData : MysekaiEventDataBase
	{
		public int CharacterUnitId { get; set; }

		public PhotoShotCallCharacterEventData(MysekaiEventType type, int characterUnitId)
			: base(MysekaiEventType.PhotoShotCallCharacter)
		{
			CharacterUnitId = characterUnitId;
		}
	}
}
