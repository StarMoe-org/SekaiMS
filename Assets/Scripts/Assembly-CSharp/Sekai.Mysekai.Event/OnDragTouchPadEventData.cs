namespace Sekai.Mysekai.Event
{
	public class OnDragTouchPadEventData : global::Sekai.Mysekai.MysekaiEventDataBase
	{
		public readonly global::Sekai.Mysekai.TouchData TouchData;

		public OnDragTouchPadEventData(global::Sekai.Mysekai.TouchData touchData)
			: base(global::Sekai.Mysekai.MysekaiEventType.PhotoShotTouchPad)
		{
			TouchData = touchData;
		}
	}
}
