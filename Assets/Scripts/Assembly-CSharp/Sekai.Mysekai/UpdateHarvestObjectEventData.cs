namespace Sekai.Mysekai
{
	public class UpdateHarvestObjectEventData : MysekaiEventDataBase
	{
		public int SiteId { get; }

		public int PositionX { get; }

		public int PositionZ { get; }

		public UpdateHarvestObjectEventData(int siteId, int positionX, int positionZ)
			: base(MysekaiEventType.UpdateHarvestObject)
		{
			SiteId = siteId;
			PositionX = positionX;
			PositionZ = positionZ;
		}
	}
}
