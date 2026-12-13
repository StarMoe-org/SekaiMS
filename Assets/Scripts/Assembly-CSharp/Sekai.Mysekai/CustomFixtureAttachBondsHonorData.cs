namespace Sekai.Mysekai
{
	public class CustomFixtureAttachBondsHonorData
	{
		public readonly int BondsHonorId;

		public readonly bool IsFullSize;

		public readonly int BondsHonorWordId;

		public readonly bool IsInverse;

		public readonly bool IsUnitVirtualSinger;

		public CustomFixtureAttachBondsHonorData(int bondsHonorId, bool isFullSize, int bondsHonorWordId, bool isInverse, bool isUnitVirtualSinger)
		{
			BondsHonorId = bondsHonorId;
			IsFullSize = isFullSize;
			BondsHonorWordId = bondsHonorWordId;
			IsInverse = isInverse;
			IsUnitVirtualSinger = isUnitVirtualSinger;
		}
	}
}
