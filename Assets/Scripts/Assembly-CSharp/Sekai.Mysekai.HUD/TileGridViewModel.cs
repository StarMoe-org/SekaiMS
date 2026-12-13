namespace Sekai.Mysekai.HUD
{
	public class TileGridViewModel
	{
		private readonly GridType _gridType;

		public float FixtureStackHeight { get; private set; }

		public TileGridViewModel(GridType gridType)
		{
			_gridType = gridType;
		}

		public void RefreshViewModel(float fixtureStackHeight)
		{
			FixtureStackHeight = fixtureStackHeight;
		}
	}
}
