namespace Sekai
{
	public struct HonorCustomize
	{
		public int BackgroundId;

		public int WordId;

		public bool HasBackground => BackgroundId > 0;

		public bool HasWord => WordId > 0;

		public HonorCustomize(int backgroundId, int wordId)
		{
			this.BackgroundId = backgroundId;
			this.WordId = wordId;
		}

		public static HonorCustomize FromProfileHonor(UserProfileHonor profileHonor)
		{
			int backgroundId;
			int wordId;
			if (profileHonor != null)
			{
				backgroundId = ((int?)profileHonor.honorBackgroundId).GetValueOrDefault();
				wordId = ((int?)profileHonor.honorWordId).GetValueOrDefault();
			}
			else
			{
				backgroundId = 0;
				wordId = 0;
			}
			return new HonorCustomize
			{
				BackgroundId = backgroundId,
				WordId = wordId
			};
		}
	}
}
