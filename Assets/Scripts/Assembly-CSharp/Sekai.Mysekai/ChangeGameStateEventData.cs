namespace Sekai.Mysekai
{
	public class ChangeGameStateEventData : MysekaiEventDataBase
	{
		public GameStateType NextState { get; private set; }

		public ChangeGameStateEventData(GameStateType status)
			: base(MysekaiEventType.ChangeGameState)
		{
			NextState = status;
		}
	}
}
