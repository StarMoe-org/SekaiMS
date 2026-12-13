namespace Sekai.Mysekai
{
	public class DebugChangeSiteEnvironmentEventData : MysekaiEventDataBase
	{
		public readonly int Id;

		public DebugChangeSiteEnvironmentEventData(int id)
			: base(MysekaiEventType.DebugChangeSiteEnvironment)
		{
			Id = id;
		}
	}
}
