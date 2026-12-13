namespace Sekai.Mysekai
{
	public sealed class UpdateCustomPhotoSiteLayoutedCountEventData : MysekaiEventDataBase
	{
		public readonly int PhotoSeq;

		public UpdateCustomPhotoSiteLayoutedCountEventData(int photoSeq)
			: base(MysekaiEventType.UpdateCustomPhotoSiteLayoutedCount)
		{
			PhotoSeq = photoSeq;
		}
	}
}
