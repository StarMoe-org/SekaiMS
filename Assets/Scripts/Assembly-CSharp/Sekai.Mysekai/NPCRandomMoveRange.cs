namespace Sekai.Mysekai
{
	public struct NPCRandomMoveRange
	{
		public int MinDistance;

		public int MaxDistance;

		public NPCRandomMoveRange(int minDistance, int maxDistance)
		{
			this.MinDistance = minDistance;
			this.MaxDistance = maxDistance;
		}
	}
}
