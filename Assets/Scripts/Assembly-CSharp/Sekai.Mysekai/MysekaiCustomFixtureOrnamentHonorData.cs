namespace Sekai.Mysekai
{
	public sealed class MysekaiCustomFixtureOrnamentHonorData
	{
		public readonly global::Sekai.HonorUtility.ViewData HonorData;

		public readonly global::Sekai.BondsUtility.BondsHonorStruct BondsHonorData;

		public MysekaiCustomFixtureOrnamentHonorData(global::Sekai.HonorUtility.ViewData honorData)
		{
			HonorData = honorData;
		}

		public MysekaiCustomFixtureOrnamentHonorData(global::Sekai.BondsUtility.BondsHonorStruct bondsHonorData)
		{
			BondsHonorData = bondsHonorData;
		}
	}
}
