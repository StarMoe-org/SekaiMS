using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiGateInvitationDetailInfoView : MysekaiGateDetailInfoViewBase<MysekaiGateInvitationDetailInfoViewDataModel>
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _contentCanvasGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _itemNameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader _thumbnailLoader;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _decideButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsBalloon _inInvitationBalloon;

		public override void Setup(MysekaiGateInvitationDetailInfoViewDataModel viewDataModel)
		{
			_viewDataModel = viewDataModel;
			Setup();
		}

		private void Setup()
		{
			SetupContent();
			SetupDecideButton();
			SetupInInvitationBalloon();
		}

		private void SetupContent()
		{
			MysekaiGateInvitationDetailInfoViewDataModel viewDataModel = _viewDataModel;
			global::UnityEngine.CanvasGroup contentCanvasGroup;
			float alpha;
			if (viewDataModel.IsEmpty)
			{
				contentCanvasGroup = _contentCanvasGroup;
				alpha = 0f;
			}
			else
			{
				MysekaiItemModel mysekaiItemModel = viewDataModel.MysekaiItemModel;
				_itemNameText.SetText(mysekaiItemModel.ItemName);
				MysekaiGateInvitationDetailInfoViewDataModel viewDataModel2 = _viewDataModel;
				_thumbnailLoader.Load(viewDataModel2.ThumbnailAssetBundleName, viewDataModel2.ThumbnailFileName);
				contentCanvasGroup = _contentCanvasGroup;
				alpha = 1f;
			}
			contentCanvasGroup.alpha = alpha;
		}

		private void SetupDecideButton()
		{
			MysekaiGateInvitationDetailInfoViewDataModel viewDataModel = _viewDataModel;
			bool isAbleToDecide = viewDataModel.IsAbleToDecide;
			if (isAbleToDecide)
			{
				_decideButton.RemoveAllAndAddListener(viewDataModel.InvokeOnDecide);
			}
			_decideButton.enabled = isAbleToDecide;
		}

		private void SetupInInvitationBalloon()
		{
			MysekaiGateInvitationDetailInfoViewDataModel viewDataModel = _viewDataModel;
			_inInvitationBalloon.Enable = viewDataModel.InInvitation;
		}

		public override void Release()
		{
		}
	}
}
