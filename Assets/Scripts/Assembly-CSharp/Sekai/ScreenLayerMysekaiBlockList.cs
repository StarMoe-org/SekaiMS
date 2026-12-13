using UnityEngine;

namespace Sekai
{
	public sealed class ScreenLayerMysekaiBlockList : ScreenLayer
	{
		[global::UnityEngine.SerializeField]
		private BlockList blockList;

		protected override void OnInitComponent()
		{
			blockList.Initialize(resetContentPosition: false);
			blockList.onOpenProfile = OnOpenProfile;
		}

		private void OnOpenProfile(BlockUserViewData viewData)
		{
			if (viewData != null)
			{
				
				ScreenManager.Instance.PushUIScreen(MenuScreenType.MysekaiOtherProfile);
			}
		}
	}
}
