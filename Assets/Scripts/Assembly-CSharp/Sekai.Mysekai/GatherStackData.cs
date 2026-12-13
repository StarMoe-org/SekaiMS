namespace Sekai.Mysekai
{
	public class GatherStackData : IHarvestActionStack
	{
		public MysekaiConstants.HarvestActionStackType ActionStackType => MysekaiConstants.HarvestActionStackType.Gather;

		public string ResourceType { get; private set; }

		public int ResourceId { get; private set; }

		public int PositionX { get; private set; }

		public int PositionZ { get; private set; }

		public int Seq { get; private set; }

		public int Hp { get; private set; }

		public int SiteId { get; private set; }

		public int Quantity { get; private set; }

		public GatherStackData(string resourceType, int resourceId, int hp, int positionX, int positionZ, int seq, int siteId, int quantity)
		{
			ResourceType = resourceType;
			ResourceId = resourceId;
			PositionX = positionX;
			PositionZ = positionZ;
			Seq = seq;
			Hp = hp;
			SiteId = siteId;
			Quantity = quantity;
		}
	}
}
