namespace Sekai.Mysekai
{
	public sealed class FixtureFilterSettingChangedEventData : MysekaiEventDataBase
	{
		public readonly MysekaiFixtureFilteredData FixtureFilteredData;

		public FixtureFilterSettingChangedEventData(MysekaiFixtureFilteredData fixtureFilteredData)
			: base(MysekaiEventType.FixtureFilterSettingChanged)
		{
			FixtureFilteredData = fixtureFilteredData;
		}
	}
}
