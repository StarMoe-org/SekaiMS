namespace Sekai.Mysekai
{
	public class HideGridEventData : MysekaiEventDataBase
	{
		public static readonly HideGridEventData Default = new HideGridEventData();

		public HideGridEventData()
			: base(MysekaiEventType.HideGrid)
		{
		}
	}
}
