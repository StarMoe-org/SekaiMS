namespace Sekai.Mysekai
{
	public class ChangeEditLayoutEventData : MysekaiEventDataBase
	{
		public readonly MysekaiLayoutType Next;

		public ChangeEditLayoutEventData(MysekaiLayoutType type)
			: base(MysekaiEventType.ChangeLayoutType)
		{
			Next = type;
		}
	}
}
