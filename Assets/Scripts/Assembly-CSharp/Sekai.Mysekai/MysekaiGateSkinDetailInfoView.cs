using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiGateSkinDetailInfoView : MysekaiGateDetailInfoViewBase<MysekaiGateSkinDetailInfoViewDataModel>
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _gateSkinNameText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _releaseMaterialRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.FixedSizeReuseScroller _releaseMaterialScroller;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _releaseButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _changeButton;

		[global::UnityEngine.SerializeField]
		private Object3DPreview _object3DPreview;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsBalloon _inSetupBalloon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsBalloon _notSetupBalloon;

		public override void Setup(MysekaiGateSkinDetailInfoViewDataModel viewDataModel)
		{
			_viewDataModel = viewDataModel;
			Setup();
		}

		private void Setup()
		{
			MysekaiGateSkinModel mysekaiGateSkinModel = _viewDataModel.MysekaiGateSkinModel;
			_gateSkinNameText.SetText(mysekaiGateSkinModel.GateSkinName);
			Setup3DPreview().Forget();
			SetupReleaseMaterial();
			SetupReleaseButton();
			SetupChangeButton();
			SetupBalloon();
		}

		private void SetupReleaseMaterial()
		{
			MysekaiGateSkinDetailInfoViewDataModel viewDataModel = _viewDataModel;
			global::UnityEngine.RectTransform releaseMaterialRoot = _releaseMaterialRoot;
			bool isReleased = viewDataModel.IsReleased;
			global::UnityEngine.GameObject gameObject = releaseMaterialRoot.gameObject;
			if (isReleased)
			{
				gameObject.SetActive(value: false);
				return;
			}
			gameObject.SetActive(value: true);
			_releaseMaterialScroller.onUpdateItem.AddListener((int dataIndex, int _, global::UnityEngine.GameObject obj) =>
			{
				SetupCell(dataIndex, obj);
			});
			MysekaiGateLevelUpMaterialCell.ViewData[] releaseMaterialCellViewDataArray = _viewDataModel.ReleaseMaterialCellViewDataArray;
			_releaseMaterialScroller.Refresh(releaseMaterialCellViewDataArray.Length);
		}

		private void SetupCell(int dataIndex, global::UnityEngine.GameObject obj)
		{
			MysekaiGateLevelUpMaterialCell component = obj.GetComponent<MysekaiGateLevelUpMaterialCell>();
			MysekaiGateLevelUpMaterialCell.ViewData[] releaseMaterialCellViewDataArray = _viewDataModel.ReleaseMaterialCellViewDataArray;
			int num = releaseMaterialCellViewDataArray.Length;
			component.Setup(releaseMaterialCellViewDataArray[dataIndex]);
		}

		private async global::Cysharp.Threading.Tasks.UniTask Setup3DPreview()
		{
			FixtureController fixtureController = await CreateFixtureGateAsync(this.GetCancellationTokenOnDestroy());
			_object3DPreview.Setup(fixtureController.ViewObject, isNeedRotator: true, 1f, 0f, fixtureController);
		}

		private async global::Cysharp.Threading.Tasks.UniTask<global::Sekai.Mysekai.FixtureController> CreateFixtureGateAsync(global::System.Threading.CancellationToken ct)
		{
			FixtureController fixtureController;
			if (!ct.IsCancellationRequested)
			{
				fixtureController = await FixtureFactory.CreateFixtureGateAsync(_viewDataModel.MysekaiGateSkinModel);
				if (!global::CP.GameObjectUtility.IsNull(fixtureController))
				{
					fixtureController.SetupDummy(MysekaiFixtureUtility.GetMysekaiGateFixtureId(), 1);
					return fixtureController;
				}
			}
			fixtureController = null;
			return fixtureController;
		}

		private void SetupReleaseButton()
		{
			MysekaiGateSkinDetailInfoViewDataModel viewDataModel = _viewDataModel;
			_releaseButton.SetActive(!viewDataModel.IsReleased);
			MysekaiGateSkinDetailInfoViewDataModel viewDataModel2 = _viewDataModel;
			if (!viewDataModel2.IsReleased)
			{
				global::Sekai.UI.CustomButton releaseButton = _releaseButton;
				if (viewDataModel2.IsAbleToRelease)
				{
					releaseButton.enabled = true;
					_releaseButton.RemoveAllAndAddListener(_viewDataModel.InvokeOnReleaseGateSkin);
				}
				else
				{
					releaseButton.enabled = false;
				}
			}
		}

		private void SetupChangeButton()
		{
			MysekaiGateSkinDetailInfoViewDataModel viewDataModel = _viewDataModel;
			_changeButton.SetActive(viewDataModel.IsReleased);
			MysekaiGateSkinDetailInfoViewDataModel viewDataModel2 = _viewDataModel;
			if (viewDataModel2.IsReleased)
			{
				global::Sekai.UI.CustomButton changeButton = _changeButton;
				if (viewDataModel2.IsAbleToChange)
				{
					changeButton.enabled = true;
					_changeButton.RemoveAllAndAddListener(_viewDataModel.InvokeOnChangeGateSkin);
				}
				else
				{
					changeButton.enabled = false;
				}
			}
		}

		private void SetupBalloon()
		{
			MysekaiGateSkinDetailInfoViewDataModel viewDataModel = _viewDataModel;
			_inSetupBalloon.Enable = viewDataModel.ShowsInSetupInfo;
			bool flag = string.IsNullOrEmpty(_viewDataModel.NotSetupMessage);
			global::Sekai.UIPartsBalloon notSetupBalloon = _notSetupBalloon;
			if (flag)
			{
				notSetupBalloon.Enable = false;
				return;
			}
			notSetupBalloon.Enable = true;
			MysekaiGateSkinDetailInfoViewDataModel viewDataModel2 = _viewDataModel;
			_notSetupBalloon.MessageText = viewDataModel2.NotSetupMessage;
		}

		public override void Release()
		{
			_object3DPreview.Release();
		}
	}
}
