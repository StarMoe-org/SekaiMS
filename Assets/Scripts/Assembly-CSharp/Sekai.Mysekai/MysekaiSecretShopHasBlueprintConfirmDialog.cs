using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiSecretShopHasBlueprintConfirmDialog : global::Sekai.Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private UIPartsBlueprintThumbnail _purchaseBlueprintThumbnail;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsItemThumbnail _surplusBlueprintThumbnail;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _purchaseBlueprintText;

		private SecretShopHasBlueprintConfirmViewModel _viewModel;

		public void Setup(SecretShopHasBlueprintConfirmViewModel viewModel)
		{
			_viewModel = viewModel;
			RefreshView();
		}

		private void RefreshView()
		{
			SecretShopHasBlueprintConfirmViewModel viewModel = _viewModel;
			_purchaseBlueprintThumbnail.Setup(viewModel.BlueprintId);
			SecretShopHasBlueprintConfirmViewModel viewModel2 = _viewModel;
			_purchaseBlueprintText.SetText(viewModel2.BlueprintName);
			global::Sekai.UserResource userResource = new global::Sekai.UserResource(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiItem(global::Sekai.MysekaiItemType.surplus_blueprint), 1);
			_surplusBlueprintThumbnail.Setup(userResource);
		}
	}
}
