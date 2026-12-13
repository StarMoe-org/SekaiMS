using Sekai.Mysekai.Data;
using Sekai.Mysekai.HUD;
using UnityEngine.Rendering;

namespace Sekai.Mysekai
{
	public sealed class SiteEnvironmentViewModel
	{
		public static readonly SiteEnvironmentViewModel Instance = new SiteEnvironmentViewModel();

		public readonly EnvironmentShaderViewModel Shader = new EnvironmentShaderViewModel();

		public readonly SiteTreasureShadowViewModel TreasureShadow = new SiteTreasureShadowViewModel();

		public global::Sekai.Mysekai.Data.SiteEnvironmentConfig CurrentConfig;

		public global::UnityEngine.Rendering.VolumeProfile CurrentPostProcessingProfile;

		public global::Sekai.Mysekai.HUD.GridColorProfile GridColorProfile;
	}
}
