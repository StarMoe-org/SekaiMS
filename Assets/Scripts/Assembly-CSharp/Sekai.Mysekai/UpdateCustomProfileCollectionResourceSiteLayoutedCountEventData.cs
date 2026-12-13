namespace Sekai.Mysekai
{
	public sealed class UpdateCustomProfileCollectionResourceSiteLayoutedCountEventData : MysekaiEventDataBase
	{
		public readonly int CustomProfileResourceId;

		public UpdateCustomProfileCollectionResourceSiteLayoutedCountEventData(int customProfileResourceId)
			: base(MysekaiEventType.UpdateCustomProfileCollectionResourceSiteLayoutedCount)
		{
			CustomProfileResourceId = customProfileResourceId;
		}
	}
}
