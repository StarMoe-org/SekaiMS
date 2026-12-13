namespace Sekai.Mysekai
{
	public class FixtureCustomData
	{
		public int CustomType { get; set; }

		public int CustomFixtureId { get; set; }

		public int ResourceId { get; set; }

		public float Rotation { get; set; }

		public bool IsTraining { get; set; }

		public bool IsFullSize { get; set; }

		public int? MusicAssetVariantId { get; set; }

		public int HonorBackgroundId { get; set; }

		public int HonorWordId { get; set; }

		public int PhotoSeq { get; set; }

		public FixtureCustomData()
		{
		}

		public FixtureCustomData(FixtureCustomData customData)
		{
			int num = customData.CustomType;
			int num2 = customData.CustomFixtureId;
			CustomType = num;
			CustomFixtureId = num2;
			ResourceId = customData.ResourceId;
			Rotation = customData.Rotation;
			IsTraining = customData.IsTraining;
			IsFullSize = customData.IsFullSize;
			MusicAssetVariantId = customData.MusicAssetVariantId;
			int num3 = customData.HonorBackgroundId;
			int num4 = customData.HonorWordId;
			HonorBackgroundId = num3;
			HonorWordId = num4;
			PhotoSeq = customData.PhotoSeq;
		}
	}
}
