using CP;

namespace Sekai.Mysekai
{
	public sealed class CustomProfileCollectionResourceSiteLayoutedData : SiteLayoutedDataBase
	{
		public CustomProfileCollectionResourceSiteLayoutedData(int customProfileResourceId)
			: base(customProfileResourceId)
		{
		}

		public override void IncrementLayoutedCount()
		{
			int layoutedCount = LayoutedCount;
			base.IncrementLayoutedCount();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateCustomProfileCollectionResourceSiteLayoutedCount, new UpdateCustomProfileCollectionResourceSiteLayoutedCountEventData(Id));
		}

		public override void DecrementLayoutedCount()
		{
			base.DecrementLayoutedCount();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateCustomProfileCollectionResourceSiteLayoutedCount, new UpdateCustomProfileCollectionResourceSiteLayoutedCountEventData(Id));
		}
	}
}
