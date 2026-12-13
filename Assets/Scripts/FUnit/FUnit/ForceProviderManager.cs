using System.Collections.Generic;

namespace FUnit
{
	public class ForceProviderManager
	{
		private static ForceProviderManager instance;

		private readonly global::System.Collections.Generic.List<global::FUnit.ForceProvider> forceProviders = new global::System.Collections.Generic.List<global::FUnit.ForceProvider>();

		public global::System.Collections.Generic.List<global::FUnit.ForceProvider> ForceProviders => forceProviders;

		public static ForceProviderManager GetInstance()
		{
			ForceProviderManager forceProviderManager = instance;
			if (forceProviderManager == null)
			{
				instance = new ForceProviderManager();
				forceProviderManager = instance;
			}
			return forceProviderManager;
		}

		public void RegisterProvider(ForceProvider provider)
		{
			if (!forceProviders.Contains(provider))
			{
				forceProviders.Add(provider);
			}
		}

		public void UnregisterProvider(ForceProvider provider)
		{
			forceProviders.Remove(provider);
		}

		private ForceProviderManager()
		{
		}
	}
}
