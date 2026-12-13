namespace Sekai.Mysekai
{
	public struct StackEnableData
	{
		public GridPosition TilePosition { get; private set; }

		public bool IsEnable { get; private set; }

		public StackEnableData(GridPosition center, bool enable)
		{
			TilePosition = center;
			IsEnable = enable;
		}

		public void SetPosition(GridPosition center)
		{
			TilePosition = center;
		}
	}
}
