namespace Sekai.Mysekai
{
	public class ChangeSubEditTypeEventData : MysekaiEventDataBase
	{
		public SubEditType Next { get; }

		public ChangeSubEditTypeEventData(SubEditType next)
			: base(MysekaiEventType.ChangeSubEditType)
		{
			Next = next;
		}
	}
}
