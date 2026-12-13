namespace Sekai.Mysekai
{
	public class OnUIScreenShotModeEventData : MysekaiEventDataBase
	{
		public enum SituationType
		{
			None,
			Menu,
			Fps,
			TimelineFixture,
			Talk
		}

		public readonly SituationType Situation;

		public bool ShowUI { get; }

		public OnUIScreenShotModeEventData(SituationType situation)
			: base(MysekaiEventType.OnUIScreenShotMode)
		{
			ShowUI = situation == SituationType.None;
			Situation = situation;
		}
	}
}
