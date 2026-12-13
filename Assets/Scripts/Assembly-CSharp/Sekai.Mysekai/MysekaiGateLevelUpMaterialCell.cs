using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiGateLevelUpMaterialCell : global::UnityEngine.MonoBehaviour
	{
		public class ViewData
		{
			public readonly bool IsEnough;

			public global::Sekai.UserResource UserResource { get; }

			public int NeedQuantity { get; }

			public ViewData(global::Sekai.UserResource userResource, int needQuantity)
			{
				UserResource = userResource;
				NeedQuantity = needQuantity;
				IsEnough = userResource.quantity >= needQuantity;
			}
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsItemThumbnail _itemThumbnail;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _needQuantityText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _possetionQuantityText;

		public void Setup(ViewData viewData)
		{
			_itemThumbnail.Setup(viewData.UserResource, isTapToDetail: true);
			_itemThumbnail.Interactable = true;
			_itemThumbnail.VisibleInnerText = false;
			int needQuantity = viewData.NeedQuantity;
			_needQuantityText.SetText(needQuantity.ToString());
			global::Sekai.UserResource userResource = viewData.UserResource;
			_possetionQuantityText.SetText(userResource.quantity.ToString());
			global::Sekai.UI.CustomTextMesh possetionQuantityText = _possetionQuantityText;
			bool isEnough = viewData.IsEnough;
			global::UnityEngine.Color fONT_COLOR_PINK = global::Sekai.ColorUtility.FONT_COLOR_PINK2;
			global::UnityEngine.Color fONT_COLOR_WHITE = global::Sekai.ColorUtility.FONT_COLOR_WHITE;
			possetionQuantityText.color = (isEnough ? fONT_COLOR_WHITE : fONT_COLOR_PINK);
		}
	}
}
