using System;

namespace Sekai.Mysekai
{
	public sealed class ScreenLayerMysekaiHomeBootData : global::Sekai.ScreenLayer.BootArgBase
	{
		public global::System.Action OnOpenSiteEditMode { get; }

		public ScreenLayerMysekaiHomeBootData(global::System.Action onOpenSiteEditMode)
		{
			OnOpenSiteEditMode = onOpenSiteEditMode;
		}
	}
}
