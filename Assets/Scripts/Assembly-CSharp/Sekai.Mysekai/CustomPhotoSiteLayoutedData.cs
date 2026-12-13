using CP;

namespace Sekai.Mysekai
{
	public sealed class CustomPhotoSiteLayoutedData : SiteLayoutedDataBase
	{
		public CustomPhotoSiteLayoutedData(int photoSeq)
			: base(photoSeq)
		{
		}

		public override void IncrementLayoutedCount()
		{
			base.IncrementLayoutedCount();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateCustomPhotoSiteLayoutedCount, new UpdateCustomPhotoSiteLayoutedCountEventData(Id));
		}

		public override void DecrementLayoutedCount()
		{
			base.DecrementLayoutedCount();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.UpdateCustomPhotoSiteLayoutedCount, new UpdateCustomPhotoSiteLayoutedCountEventData(Id));
		}
	}
}
