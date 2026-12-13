namespace Sekai.Mysekai
{
	public class LayoutPlanningData
	{
		public GridPosition StartPosition { get; private set; }

		public GridPosition MoveToPosition { get; private set; }

		public FixtureController Fixture { get; private set; }

		public LayoutPlanningData(GridPosition startPosition, FixtureController fixture)
		{
			Fixture = fixture;
			StartPosition = startPosition;
			MoveToPosition = startPosition;
		}

		public void UpdateMoveToPosition()
		{
			MoveToPosition = Fixture.GetGridPosition();
		}
	}
}
