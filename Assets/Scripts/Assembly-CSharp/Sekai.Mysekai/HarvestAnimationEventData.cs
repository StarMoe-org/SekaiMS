namespace Sekai.Mysekai
{
	public class HarvestAnimationEventData : MysekaiEventDataBase
	{
		private readonly AnimationEventType _animationEventType;

		public AnimationEventType AnimationEventType => _animationEventType;

		public HarvestAnimationEventData(AnimationEventType type)
			: base(MysekaiEventType.HarvestAnimationEvent)
		{
			_animationEventType = type;
		}
	}
}
