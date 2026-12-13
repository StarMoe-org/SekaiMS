using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiGateShuffleDetailInfoView : MysekaiGateDetailInfoViewBase<MysekaiGateShuffleDetailInfoViewDataModel>
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _gateNameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _settingButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _showDetailButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsBalloon _gateChangeIntervalBalloon;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _inSettingLabel;

		[global::UnityEngine.SerializeField]
		private Object3DPreview _object3DPreview;

		[global::UnityEngine.SerializeField]
		private float _previewScale = 0.7f;

		public override void Setup(MysekaiGateShuffleDetailInfoViewDataModel viewDataModel)
		{
			_viewDataModel = viewDataModel;
			Setup();
		}

		private void Setup()
		{
			MysekaiGateModel mysekaiGateModel = _viewDataModel.MysekaiGateModel;
			_gateNameText.SetText(mysekaiGateModel.GateName);
			SetupPreviewAsync(_viewDataModel.MysekaiGateModel).Forget();
			RefreshGateChangeIntervalBalloon();
			MysekaiGateShuffleDetailInfoViewDataModel viewDataModel = _viewDataModel;
			_inSettingLabel.SetActive(viewDataModel.ShowsInSetup);
			SetupSettingButton();
			SetupShowDetailButton();
		}

		private void SetupSettingButton()
		{
			MysekaiGateShuffleDetailInfoViewDataModel viewDataModel = _viewDataModel;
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

		private async global::Cysharp.Threading.Tasks.UniTask SetupPreviewAsync(MysekaiGateModel mysekaiGateModel)
		{
			global::System.Threading.CancellationToken cancellationTokenOnDestroy = this.GetCancellationTokenOnDestroy();
			if (!cancellationTokenOnDestroy.IsCancellationRequested)
			{
				FixtureController fixtureController = await FixtureFactory.CreateFixtureGateAsync(mysekaiGateModel, cancellationTokenOnDestroy);
				if (!global::CP.GameObjectUtility.IsNull(fixtureController))
				{
					fixtureController.SetupDummy(MysekaiFixtureUtility.GetMysekaiGateFixtureId(), 1);
					_object3DPreview.Setup(fixtureController.ViewObject, isNeedRotator: true, _previewScale, 1.679583f, fixtureController, new global::UnityEngine.Vector3
					{
						y = -42.60211f
					});
				}
			}
		}

		public override void Release()
		{
			_object3DPreview.Release();
			_viewDataModel = null;
		}
	}
}
