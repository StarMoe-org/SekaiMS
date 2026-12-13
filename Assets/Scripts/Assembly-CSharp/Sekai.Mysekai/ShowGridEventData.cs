namespace Sekai.Mysekai
{
	public class ShowGridEventData : MysekaiEventDataBase
	{
		public MysekaiLayoutType LayoutType { get; private set; }

		public ShowGridEventData(MysekaiLayoutType layoutType)
			: base(MysekaiEventType.ShowGrid)
		{
			LayoutType = layoutType;
		}
	}
}
