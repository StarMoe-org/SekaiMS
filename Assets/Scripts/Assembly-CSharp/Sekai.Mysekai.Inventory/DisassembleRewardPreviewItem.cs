using Sekai.UI;
using Sekai.Utility;
using UnityEngine;

namespace Sekai.Mysekai.Inventory
{
	public class DisassembleRewardPreviewItem : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsItemThumbnail thumbnail;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh nameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh quantityText;

		public void Setup(global::Sekai.UserResource resource)
		{
			thumbnail.Setup(resource, isTapToDetail: true);
			nameText.text = global::Sekai.Utility.ResourceBoxUtility.GetResourceName(resource);
			quantityText.text = resource.quantity.ToString();
			thumbnail.ShowInnerText(isShow: false);
		}

		public void RefreshQuantity(int num)
		{
			quantityText.text = ((int)num).ToString();
		}
	}
}
