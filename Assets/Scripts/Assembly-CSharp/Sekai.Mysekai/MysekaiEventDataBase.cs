namespace Sekai.Mysekai
{
	public abstract class MysekaiEventDataBase
	{
		public MysekaiEventType EventType { get; private set; }

		protected MysekaiEventDataBase(MysekaiEventType type)
		{
			EventType = type;
		}
	}
}
