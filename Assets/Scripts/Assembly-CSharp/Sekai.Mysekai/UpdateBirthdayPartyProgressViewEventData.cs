namespace Sekai.Mysekai
{
	public class UpdateBirthdayPartyProgressViewEventData : MysekaiEventDataBase
	{
		public readonly DeliveryActionStateType ActionState;

		public readonly bool IsProgressUpdate;

		public readonly int CurrentMaterialQuantity;

		public readonly int BeforeBirthdayDeliveryPoint;

		public readonly int CurrentBirthdayDeliveryPoint;

		public readonly int AddBirthdayDeliveryPoint;

		public readonly float AnimationTime;

		public UpdateBirthdayPartyProgressViewEventData(DeliveryActionStateType actionState, BirthdayPartySiteData birthdayPartySiteData = null, int addPoint = 0, float deltaTime = 0f, bool isProgressUpdate = true)
			: base(MysekaiEventType.UpdateBirthdayPartyProgressView)
		{
			ActionState = actionState;
			AnimationTime = deltaTime;
			IsProgressUpdate = isProgressUpdate;
			if (isProgressUpdate)
			{
				if (birthdayPartySiteData != null)
				{
					CurrentMaterialQuantity = birthdayPartySiteData.CurrentCostItemQuantity;
					int num = (BeforeBirthdayDeliveryPoint = birthdayPartySiteData.SynchronizedDeliveryPoint);
					CurrentBirthdayDeliveryPoint = birthdayPartySiteData.UnsynchronizedDeliveryPoint + num;
				}
				AddBirthdayDeliveryPoint = addPoint;
				AnimationTime = deltaTime;
			}
		}
	}
}
