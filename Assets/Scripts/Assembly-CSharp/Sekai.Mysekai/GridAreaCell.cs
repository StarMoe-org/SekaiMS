namespace Sekai.Mysekai
{
	public class GridAreaCell
	{
		public GridPosition TilePosition { get; private set; }

		public void SetPosition(GridPosition tilePosition)
		{
			TilePosition = tilePosition;
		}
	}
}
