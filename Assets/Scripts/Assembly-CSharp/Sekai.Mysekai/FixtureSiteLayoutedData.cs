using CP;

namespace Sekai.Mysekai
{
	public sealed class FixtureSiteLayoutedData : SiteLayoutedDataBase
	{
		public readonly int FixtureColorId;

		public FixtureSiteLayoutedData(int fixtureId, int fixtureColorId)
			: base(fixtureId)
		{
			FixtureColorId = fixtureColorId;
		}

		public override void IncrementLayoutedCount()
		{
			int layoutedCount = LayoutedCount;
			base.IncrementLayoutedCount();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateFixtureCount, new UpdateFixtureEventData(Id, FixtureColorId));
		}

		public override void DecrementLayoutedCount()
		{
			base.DecrementLayoutedCount();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateFixtureCount, new UpdateFixtureEventData(Id, FixtureColorId));
		}
	}
}
