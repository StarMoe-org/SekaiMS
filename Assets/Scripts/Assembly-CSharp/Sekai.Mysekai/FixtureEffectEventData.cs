namespace Sekai.Mysekai
{
	public class FixtureEffectEventData : MysekaiEventDataBase
	{
		public enum FixtureEffectEventType
		{
			Play,
			End
		}

		public FixtureEffectEventType Type { get; private set; }

		public FixtureEffectEventData(FixtureEffectEventType type)
			: base(MysekaiEventType.FixtureEffectEvent)
		{
			Type = type;
		}
	}
}
