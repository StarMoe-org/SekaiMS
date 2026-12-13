using System;

namespace Sekai
{
	public sealed class ScreenLayerMysekaiMyRoomBootData : ScreenLayer.BootArgBase
	{
		public global::System.Action OnOpenSiteEditMode { get; }

		public global::System.Action OnUnlockSiteLevel { get; set; }

		public ScreenLayerMysekaiMyRoomBootData(global::System.Action onOpenSiteEditMode, global::System.Action onUnlockSiteLevel)
		{
			OnOpenSiteEditMode = onOpenSiteEditMode;
			OnUnlockSiteLevel = onUnlockSiteLevel;
		}
	}
}
