using CP;

namespace Sekai.Mysekai
{
	public sealed class CanvasSiteLayoutedData : SiteLayoutedDataBase
	{
		public readonly int CardId;

		public readonly bool IsSpecialTraining;

		public CanvasSiteLayoutedData(int fixtureId, int cardId, bool isSpecialTraining)
			: base(fixtureId)
		{
			CardId = cardId;
			IsSpecialTraining = isSpecialTraining;
		}

		public override void IncrementLayoutedCount()
		{
			int layoutedCount = LayoutedCount;
			base.IncrementLayoutedCount();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateFixtureCount, new UpdateFixtureEventData(Id, 1, CardId, IsSpecialTraining));
		}

		public override void DecrementLayoutedCount()
		{
			base.DecrementLayoutedCount();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateFixtureCount, new UpdateFixtureEventData(Id, 1, CardId, IsSpecialTraining));
		}
	}
}
