namespace Sekai.Mysekai
{
	public class SwitchFixtureActiveStatusEventData : MysekaiEventDataBase
	{
		public bool IsActive { get; }

		public SwitchFixtureActiveStatusEventData(bool isActive)
			: base(MysekaiEventType.SwitchFixtureActiveStatus)
		{
			IsActive = isActive;
		}
	}
}
