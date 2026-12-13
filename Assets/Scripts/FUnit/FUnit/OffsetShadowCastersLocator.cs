namespace FUnit
{
	public static class OffsetShadowCastersLocator
	{
		private static OffsetShadowCastersRegistry instance;

		public static bool HasInstance => instance != null;

		public static bool TryGetInstance(out OffsetShadowCastersRegistry outInstance)
		{
			if (instance == null)
			{
				instance = OffsetShadowCastersRegistry.Instance;
			}
			outInstance = instance;
			return instance != null;
		}

		public static void RegisterInstance(OffsetShadowCastersRegistry newInstance)
		{
			instance = newInstance;
		}

		public static void ClearInstance(OffsetShadowCastersRegistry oldInstance)
		{
			if (instance == oldInstance)
			{
				instance = null;
			}
		}

		public static void ClearInstance()
		{
			instance = null;
		}
	}
}
