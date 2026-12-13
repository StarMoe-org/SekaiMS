using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiConvertStartConfirmDialog : global::Sekai.Common2ButtonDialog
	{
		[global::UnityEngine.SerializeField]
		private UIPartsMysekaiConvertItem _obtainedConvertItem;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _itemNameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _convertTimeText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsBalloon _shortenByJoinedPassBalloon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _passExpirationWarningText;

		private MysekaiConvertStartConfirmViewModel _viewModel;

		public void Setup(MysekaiConvertStartConfirmViewModel viewModel)
		{
			_viewModel = viewModel;
			RefreshView();
		}

		private void RefreshView()
		{
			MysekaiConvertStartConfirmViewModel viewModel = _viewModel;
			if (viewModel != null)
			{
				_obtainedConvertItem.Setup(viewModel.convertItemModel);
				IMysekaiConvertItemModel convertItemModel = _viewModel.convertItemModel;
				_itemNameText.SetText(convertItemModel.ObtainedItemName);
				MysekaiConvertStartConfirmViewModel viewModel2 = _viewModel;
				_convertTimeText.SetText(viewModel2.convertTimeString);
				MysekaiConvertStartConfirmViewModel viewModel3 = _viewModel;
				_shortenByJoinedPassBalloon.Enable = viewModel3.IsShowsShortenByJoinedPassBalloon();
				MysekaiConvertStartConfirmViewModel viewModel4 = _viewModel;
				_shortenByJoinedPassBalloon.MessageText = viewModel4.GetShortenByJoinedPassMessage();
				RefreshPassExpirationWarning();
			}
		}

		private void RefreshPassExpirationWarning()
		{
			MysekaiConvertStartConfirmViewModel viewModel = _viewModel;
			if (viewModel != null)
			{
				_passExpirationWarningText.SetActive(viewModel.IsShowsPassExpirationWarning());
			}
		}

		protected override void Update()
		{
			base.Update();
			RefreshPassExpirationWarning();
		}
	}
}
