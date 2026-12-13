namespace Sekai.Mysekai
{
	public class ChangeTargetWallEventData : MysekaiEventDataBase
	{
		public Wall NextTarget { get; private set; }

		public ChangeTargetWallEventData(Wall wall)
			: base(MysekaiEventType.ChangeTargetWall)
		{
			NextTarget = wall;
		}
	}
}
