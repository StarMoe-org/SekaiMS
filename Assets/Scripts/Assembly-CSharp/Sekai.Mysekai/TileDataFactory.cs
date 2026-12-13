namespace Sekai.Mysekai
{
	public static class TileDataFactory
	{
		public static TileData Create()
		{
			TileDataPool instance = TileDataPool.Instance;
			instance.AllocationCounter += 1;
			TileData result = default;
			result.Allocate();
			return result;
		}
	}
}
