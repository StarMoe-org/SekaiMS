namespace Sekai.Mysekai
{
	public class ChangeGridSettingsEventData : MysekaiEventDataBase
	{
		public static readonly ChangeGridSettingsEventData Default = new ChangeGridSettingsEventData();

		private ChangeGridSettingsEventData()
			: base(MysekaiEventType.ChangeGridSettings)
		{
		}
	}
}
