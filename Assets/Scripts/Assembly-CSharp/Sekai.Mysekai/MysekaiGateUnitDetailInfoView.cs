using System.Threading;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiGateUnitDetailInfoView : MysekaiGateDetailInfoViewBase<MysekaiGateUnitDetailInfoViewDataModel>
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _gateNameText;

		[global::UnityEngine.SerializeField]
		private MysekaiGateUnitDetailLevelUpView _levelUpView;

		[global::UnityEngine.SerializeField]
		private MysekaiGateUnitDetailLevelUpMaterialView _levelUpMaterialView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _settingButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _showDetailButton;

		[global::UnityEngine.SerializeField]
		private MysekaiGateUnitDetailPreview _preview;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsBalloon _notEnoughMaterialBalloon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsBalloon _gateChangeIntervalBalloon;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _inSettingLabel;

		public override void Setup(MysekaiGateUnitDetailInfoViewDataModel viewDataModel)
		{
			_viewDataModel = viewDataModel;
			Setup();
		}

		private void Setup()
		{
			MysekaiGateModel mysekaiGateModel = _viewDataModel.MysekaiGateModel;
			_gateNameText.SetText(mysekaiGateModel.GateName);
			MysekaiGateUnitDetailInfoViewDataModel viewDataModel = _viewDataModel;
			_levelUpView.Setup(viewDataModel.MysekaiGateModel, viewDataModel.InvokeOnLevelUpGate);
			MysekaiGateUnitDetailInfoViewDataModel viewDataModel2 = _viewDataModel;
			_preview.SetupAsync(viewDataModel2.MysekaiGateModel).Forget();
			SetupLevelUpMaterialView();
			SetupBalloon();
			MysekaiGateUnitDetailInfoViewDataModel viewDataModel3 = _viewDataModel;
			_inSettingLabel.SetActive(viewDataModel3.ShowsInSetup);
			SetupSettingButton();
			SetupShowDetailButton();
		}

		private void SetupLevelUpMaterialView()
		{
			MysekaiGateUnitDetailInfoViewDataModel viewDataModel = _viewDataModel;
			MysekaiGateUnitDetailLevelUpMaterialView levelUpMaterialView = _levelUpMaterialView;
			if (viewDataModel.IsMaxLevel)
			{
				levelUpMaterialView.Hide();
				return;
			}
			levelUpMaterialView.Show();
			MysekaiGateUnitDetailInfoViewDataModel viewDataModel2 = _viewDataModel;
			_levelUpMaterialView.Setup(viewDataModel2.LevelUpMaterialCellViewDataArray);
		}

		private void SetupSettingButton()
		{
			MysekaiGateUnitDetailInfoViewDataModel viewDataModel = _viewDataModel;
			global::Sekai.UI.CustomButton settingButton = _settingButton;
			if (viewDataModel.IsAbleToSetup)
			{
				settingButton.enabled = true;
				_settingButton.RemoveAllAndAddListener(_viewDataModel.InvokeOnSetupGate);
			}
			else
			{
				settingButton.enabled = false;
			}
		}

		private void SetupShowDetailButton()
		{
			_showDetailButton.RemoveAllAndAddListener(_viewDataModel.InvokeOnShowDetailGate);
		}

		private void SetupBalloon()
		{
			MysekaiGateUnitDetailInfoViewDataModel viewDataModel = _viewDataModel;
			_notEnoughMaterialBalloon.Enable = viewDataModel.ShowsNotEnoughMaterial;
			RefreshGateChangeIntervalBalloon();
		}

		private void Update()
		{
			RefreshGateChangeIntervalBalloon();
		}

		private void RefreshGateChangeIntervalBalloon()
		{
			if (_viewDataModel != null)
			{
				bool flag = MysekaiGateUtility.IsAllowedToChangeGate();
				global::Sekai.UIPartsBalloon gateChangeIntervalBalloon = _gateChangeIntervalBalloon;
				bool enable;
				if (flag)
				{
					enable = false;
				}
				else
				{
					gateChangeIntervalBalloon.MessageText = _viewDataModel.GetChangeGateWaitingTime();
					gateChangeIntervalBalloon = _gateChangeIntervalBalloon;
					enable = true;
				}
				gateChangeIntervalBalloon.Enable = enable;
			}
		}

		public async global::Cysharp.Threading.Tasks.UniTask PlayLevelUpEffectAsync(global::System.Threading.CancellationToken cancellationToken = default(global::System.Threading.CancellationToken))
		{
			await _preview.PlayLevelUpEffectAsync(cancellationToken);
		}

		public override void Release()
		{
			_preview.Dispose();
		}
	}
}
