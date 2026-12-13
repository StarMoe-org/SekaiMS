namespace Sekai.Mysekai
{
	public class UpdateFixtureEventData : MysekaiEventDataBase
	{
		private readonly int? _CardId;

		private readonly bool? _IsSpecialTraining;

		public int FixtureId { get; private set; }

		public int TextureId { get; private set; }

		public int? CardId => _CardId;

		public bool? IsSpecialTraining => _IsSpecialTraining;

		public UpdateFixtureEventData(int fixtureId, int textureId, int cardId, bool isSpecialTraining)
			: base(MysekaiEventType.UpdateFixtureCount)
		{
			FixtureId = fixtureId;
			TextureId = textureId;
			int? num = null;
			_CardId = cardId;
			bool? flag = null;
			_IsSpecialTraining = isSpecialTraining;
		}

		public UpdateFixtureEventData(int fixtureId, int textureId)
			: base(MysekaiEventType.UpdateFixtureCount)
		{
			FixtureId = fixtureId;
			TextureId = textureId;
			_CardId = null;
			_IsSpecialTraining = null;
		}
	}
}
