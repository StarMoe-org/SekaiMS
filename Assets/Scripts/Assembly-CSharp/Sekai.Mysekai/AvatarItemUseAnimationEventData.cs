namespace Sekai.Mysekai
{
	public class AvatarItemUseAnimationEventData
	{
		public AvatarItem Item { get; private set; }

		public string HandsDirection { get; private set; }

		public AvatarItemUseAnimationEventData(AvatarItem item, string handsDirection)
		{
			HandsDirection = handsDirection;
			Item = item;
		}
	}
}
