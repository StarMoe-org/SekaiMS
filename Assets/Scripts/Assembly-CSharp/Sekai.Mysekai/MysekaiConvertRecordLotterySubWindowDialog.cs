using System.Collections.Generic;
using Sekai.UI;

namespace Sekai.Mysekai
{
	public sealed class MysekaiConvertRecordLotterySubWindowDialog : MysekaiConvertLotterySubWindowDialogBase
	{
		protected override string FxOpenPrefabName => "fx_open_random_box_record";

		protected override string BoxAllImageName => "img_record_box_all";

		protected override string BoxImageName => $"img_record_box_{_choiceId}";

		protected override string BoxTopAllImageName => "img_record_box_top_all";

		protected override string BoxTopImageName => "img_record_box_top";

		protected override string BoxBottomAllImageName => "img_record_box_bottom_all";

		protected override string BoxBottomImageName => "img_record_box_bottom";

		protected override void SetupImages(global::System.Collections.Generic.IEnumerable<global::Sekai.UI.CustomRawImage> rawImages)
		{
			foreach (global::Sekai.UI.CustomRawImage rawImage in rawImages)
			{
				switch (rawImage.gameObject.name)
				{
				case "box":
					SetupBox(rawImage);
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
	}
}
