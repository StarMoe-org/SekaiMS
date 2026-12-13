using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiGateSkinReleaseDialog : global::Sekai.SubWindowDialog
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader _thumbnailLoader;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsCommonBalloon _skinNameBalloon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _showBalloonButton;

		public void Setup(MysekaiGateSkinModel gateSkinModel)
		{
			MysekaiGateSkinModel mysekaiGateSkinModel = gateSkinModel;
			_thumbnailLoader.Load(global::Sekai.AssetBundleNames.GetMysekaiGateLargeThumbnailName(mysekaiGateSkinModel.AssetBundleName), gateSkinModel.AssetBundleName);
			_skinNameBalloon.Initialize();
			_showBalloonButton.RemoveAllAndAddListener(() =>
			{
				MysekaiGateSkinModel mysekaiGateSkinModel2 = gateSkinModel;
				ShowBalloon(mysekaiGateSkinModel2.GateSkinName);
			});
		}

		private void ShowBalloon(string skinName)
		{
			_skinNameBalloon.Setup(skinName);
		}

		public override void Close()
		{
			_thumbnailLoader.Unload();
			base.Close();
		}
	}
}
