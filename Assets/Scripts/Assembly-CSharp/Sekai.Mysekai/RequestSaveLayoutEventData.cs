namespace Sekai.Mysekai
{
	public class RequestSaveLayoutEventData : MysekaiEventDataBase
	{
		public bool IsNextBackScreen { get; }

		public RequestSaveLayoutEventData(bool isNextBackScreen)
			: base(MysekaiEventType.RequestSaveLayout)
		{
			IsNextBackScreen = isNextBackScreen;
		}
	}
}
