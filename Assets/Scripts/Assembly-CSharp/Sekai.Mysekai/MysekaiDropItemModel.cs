using Sekai.Constants;

namespace Sekai.Mysekai
{
	public class MysekaiDropItemModel
	{
		public MysekaiUniqueID Uid { get; private set; }

		public string ResourceType { get; private set; }

		public global::Sekai.Constants.ResourceType ResourceTypeEnum { get; private set; }

		public global::Sekai.MysekaiMaterialRarityType RarityType { get; private set; }

		public int ResourceId { get; private set; }

		public int Hp { get; private set; }

		public int PositionX { get; private set; }

		public int PositionZ { get; private set; }

		public int Seq { get; private set; }

		public int SiteId { get; private set; }

		public int Quantity { get; private set; }

		public MysekaiDropItemModel(MysekaiUniqueID uid, string resourceType, global::Sekai.Constants.ResourceType resourceTypeEnum, global::Sekai.MysekaiMaterialRarityType mysekaiMaterialRarityType, int hp, int resourceId, int positionX, int positionZ, int seq, int siteId, int quantity)
		{
			Uid = uid;
			ResourceType = resourceType;
			ResourceTypeEnum = resourceTypeEnum;
			RarityType = mysekaiMaterialRarityType;
			ResourceId = resourceId;
			Hp = hp;
			Seq = seq;
			SiteId = siteId;
			PositionX = positionX;
			PositionZ = positionZ;
			Quantity = quantity;
		}

		public MysekaiDropItemModel(MysekaiUniqueID uid, global::Sekai.Constants.ResourceType resourceTypeEnum, int resourceId, global::Sekai.MysekaiMaterialRarityType mysekaiMaterialRarityType, int siteId, int quantity)
		{
			Uid = uid;
			ResourceType = resourceTypeEnum.ToString();
			ResourceTypeEnum = resourceTypeEnum;
			RarityType = mysekaiMaterialRarityType;
			PositionX = 0;
			PositionZ = 0;
			ResourceId = resourceId;
			Hp = 0;
			Seq = 0;
			SiteId = siteId;
			Quantity = quantity;
		}
	}
}
