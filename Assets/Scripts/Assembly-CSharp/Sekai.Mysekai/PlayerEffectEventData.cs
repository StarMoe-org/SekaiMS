namespace Sekai.Mysekai
{
	public class PlayerEffectEventData : MysekaiEventDataBase
	{
		public enum PlayerEffectEventType
		{
			Play,
			End
		}

		public PlayerEffectEventType Type { get; private set; }

		public PlayerEffectEventData(PlayerEffectEventType type)
			: base(MysekaiEventType.PlayerFlyingEffect)
		{
			Type = type;
		}
	}
}
