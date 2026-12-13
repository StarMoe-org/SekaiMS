namespace Sekai.Mysekai
{
	public class ChangeHarvestSiteFixtureRareIndexEvent : MysekaiEventDataBase
	{
		public int Index { get; private set; }

		public ChangeHarvestSiteFixtureRareIndexEvent(int rareIndex)
			: base(MysekaiEventType.HarvestSiteFixtureRareEffectIndex)
		{
			Index = rareIndex;
		}
	}
}
