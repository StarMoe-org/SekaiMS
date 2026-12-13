using System.Collections.Generic;
using Sekai.UI;

namespace Sekai.Mysekai
{
	public sealed class MysekaiConvertBlueprintLotterySubWindowDialog : MysekaiConvertLotterySubWindowDialogBase
	{
		private const string ANIMATION_RIBBON_OBJECT_NAME = "ribbon";

		private const string BOX_RIBBON_ALL_IMAGE_NAME = "img_blueprint_ribbon_all";

		private const string BOX_RIBBON_IMAGE_NAME = "img_blueprint_ribbon";

		protected override string FxOpenPrefabName => "fx_open_random_box_blueprint";

		protected override string BoxAllImageName => "img_blueprint_box_all";

		protected override string BoxImageName => $"img_blueprint_box_{_choiceId}";

		protected override string BoxTopAllImageName => "img_blueprint_box_top_all";

		protected override string BoxTopImageName => "img_blueprint_box_top";

		protected override string BoxBottomAllImageName => "img_blueprint_box_bottom_all";

		protected override string BoxBottomImageName => "img_blueprint_box_bottom";

		protected override void SetupImages(global::System.Collections.Generic.IEnumerable<global::Sekai.UI.CustomRawImage> rawImages)
		{
			foreach (global::Sekai.UI.CustomRawImage rawImage in rawImages)
			{
				switch (rawImage.gameObject.name)
				{
				case "box":
					SetupBox(rawImage);
					break;
				case "ribbon":
					SetupRibbon(rawImage);
					break;
				case "top":
					SetupTop(rawImage);
					break;
				case "bottom":
					SetupBottom(rawImage);
					break;
				}
			}
		}

		private void SetupRibbon(global::Sekai.UI.CustomRawImage image)
		{
			SetupRawImage(image, (_choiceId != 0) ? "img_blueprint_ribbon" : "img_blueprint_ribbon_all");
		}
	}
}
