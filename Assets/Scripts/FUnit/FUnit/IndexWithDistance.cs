namespace FUnit
{
	public struct IndexWithDistance
	{
		public int index;

		public float distance;

		public IndexWithDistance(int index, float distance)
		{
			this.index = index;
			this.distance = distance;
		}

		public override string ToString()
		{
			return $"{index} : {distance}";
		}
	}
}
