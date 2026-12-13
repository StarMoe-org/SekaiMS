namespace Sekai.Mysekai
{
	public struct EnvironmentCrossFieldParam
	{
		public int PrevSiteId;

		public int PrevPhenomenaId;

		public int NextSiteId;

		public int NextPhenomenaId;

		public float FadeAnimationDuration;

		public EnvironmentCrossFieldParam(int prevSiteId, int prevPhenomenaId, int nextSiteId, int nextPhenomenaId, float fadeAnimationDuration = 1f)
		{
			this.PrevSiteId = prevSiteId;
			this.PrevPhenomenaId = prevPhenomenaId;
			this.NextSiteId = nextSiteId;
			this.NextPhenomenaId = nextPhenomenaId;
			this.FadeAnimationDuration = fadeAnimationDuration;
		}
	}
}
