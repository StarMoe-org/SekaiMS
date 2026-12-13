namespace Sekai.Mysekai
{
	public class LayoutEditEventData : MysekaiEventDataBase
	{
		public MysekaiUniqueID UId { get; private set; }

		public EditActionType ActionType { get; }

		public LayoutEditEventData(EditActionType type, MysekaiUniqueID UId = null)
			: base(MysekaiEventType.LayoutEdit)
		{
			this.UId = UId;
			ActionType = type;
		}

		public void SetUID(MysekaiUniqueID uid)
		{
			UId = uid;
		}
	}
}
