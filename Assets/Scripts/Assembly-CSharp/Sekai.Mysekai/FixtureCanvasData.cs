namespace Sekai.Mysekai
{
	public class FixtureCanvasData
	{
		public int CardID { get; }

		public bool IsTraining { get; }

		public FixtureCanvasData(int cardID, bool isTraining)
		{
			CardID = cardID;
			IsTraining = isTraining;
		}
	}
}
