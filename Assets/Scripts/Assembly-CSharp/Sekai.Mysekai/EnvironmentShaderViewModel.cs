using UnityEngine;

namespace Sekai.Mysekai
{
	public class EnvironmentShaderViewModel
	{
		public global::UnityEngine.Light Light { get; set; }

		public EnvironmentSiteExtensionData SiteExtensionData { get; set; } = EnvironmentSiteExtensionData.Default;
	}
}
