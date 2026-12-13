using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiConvertFurnitureConsumedResourceCell : global::UnityEngine.MonoBehaviour
	{
		public class ViewData
		{
			public global::Sekai.UserResource ConsumedResource { get; }

			public int PossessionQuantity { get; }

			public bool IsEnoughResource { get; }

			public ViewData(MysekaiConvertConsumedResourceModel consumedResourceModel)
			{
				ConsumedResource = consumedResourceModel.UserResource;
				PossessionQuantity = consumedResourceModel.PossessionQuantity;
				IsEnoughResource = consumedResourceModel.IsEnoughResource;
			}
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsItemThumbnail _consumedResourceThumbnail;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _consumedQuantityText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _possessionQuantityText;

		public void Setup(ViewData viewData)
		{
			_consumedResourceThumbnail.Setup(viewData.ConsumedResource, isTapToDetail: true);
			_consumedResourceThumbnail.VisibleInnerText = false;
			global::Sekai.UserResource consumedResource = viewData.ConsumedResource;
			_consumedQuantityText.SetText(consumedResource.quantity.ToString());
			int possessionQuantity = viewData.PossessionQuantity;
			_possessionQuantityText.SetText(possessionQuantity.ToString());
			global::Sekai.UI.CustomTextMesh possessionQuantityText = _possessionQuantityText;
			bool isEnoughResource = viewData.IsEnoughResource;
			global::UnityEngine.Color fONT_COLOR_PINK = global::Sekai.ColorUtility.FONT_COLOR_PINK2;
			global::UnityEngine.Color fONT_COLOR_WHITE = global::Sekai.ColorUtility.FONT_COLOR_WHITE;
			possessionQuantityText.color = (isEnoughResource ? fONT_COLOR_WHITE : fONT_COLOR_PINK);
		}
	}
}
