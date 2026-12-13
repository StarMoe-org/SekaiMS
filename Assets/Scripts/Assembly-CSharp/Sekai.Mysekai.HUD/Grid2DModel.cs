namespace Sekai.Mysekai.HUD
{
	public sealed class Grid2DModel
	{
		public readonly GridType GridType;

		private readonly Grid2DBound _bound2D;

		private readonly global::Sekai.Mysekai.GridBound _bound;

		public Grid2DTileCount TileCount => _bound2D.TileCount;

		public Grid2DBound RoomGridBound2D => _bound2D;

		public global::Sekai.Mysekai.GridBound RoomGridBound3D => _bound;

		public bool CanPlaceFixture { get; set; } = true;

		public global::Sekai.Mysekai.GridBound[] FloatingGridBounds { get; set; }

		public global::Sekai.Mysekai.GridBound FloatingGridBound
		{
			get
			{
				global::Sekai.Mysekai.GridBound[] array = FloatingGridBounds;
				if (array.Length != 0)
				{
					return array[0];
				}
				return default;
			}
		}

		public Grid2DFillDataTable FillDataTable { get; private set; }

		public Grid2DModel(GridType gridType, global::Sekai.Mysekai.GridBound bound)
		{
			GridType = gridType;
			_bound = bound;
			FillDataTable = new Grid2DFillDataTable(_bound2D = bound.ToGrid2D(gridType));
		}

		public void ResetFill()
		{
			FillDataTable.ResetFill();
		}
	}
}
