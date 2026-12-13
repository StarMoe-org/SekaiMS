using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai.Inventory
{
	public class MaterialCostCell : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsItemThumbnail thumbnail;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh needQuantityText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh hasQuantityText;

		public void Setup(global::Sekai.UserResource resource, int needQuantity)
		{
			global::Sekai.UI.CustomTextMesh customTextMesh = needQuantityText;
			int num = needQuantity;
			customTextMesh.text = num.ToString();
			hasQuantityText.text = resource.quantity.ToString();
			global::Sekai.UI.CustomTextMesh customTextMesh2 = hasQuantityText;
			int quantity = resource.quantity;
			global::UnityEngine.Color fONT_COLOR_PINK = global::Sekai.ColorUtility.FONT_COLOR_PINK2;
			global::UnityEngine.Color wHITE_ALPHA_ = global::Sekai.ColorUtility.WHITE_ALPHA_1;
			customTextMesh2.color = ((quantity >= num) ? wHITE_ALPHA_ : fONT_COLOR_PINK);
			thumbnail.Setup(resource, isTapToDetail: true);
			thumbnail.VisibleInnerText = false;
			thumbnail.Interactable = true;
		}

		public void SetupCommonCharacterMaterial()
		{
			string text = global::Sekai.WordingManager.Get("WORD_THREE_HYPHEN");
			needQuantityText.text = text;
			hasQuantityText.text = text;
			thumbnail.Load(global::Sekai.AssetBundleNames.GetMysekaiMaterialThumbnail(MysekaiCanvasUtility.CanvasMaterialAssetbundleName), MysekaiCanvasUtility.CanvasMaterialAssetbundleName);
			thumbnail.VisibleInnerText = false;
			thumbnail.VisibleMask = false;
			thumbnail.Interactable = false;
		}
	}
}
