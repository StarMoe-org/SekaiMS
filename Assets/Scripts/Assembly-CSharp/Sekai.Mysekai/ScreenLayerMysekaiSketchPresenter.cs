using System;
using System.Collections.Generic;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Extensions;
using Sekai.Mysekai.ActionButton;
using Sekai.Service;

namespace Sekai.Mysekai
{
	public class ScreenLayerMysekaiSketchPresenter
	{
		private ScreenLayerMysekaiSketchView _view;

		private ScreenLayerMysekaiSketchModel _model;

		private global::Sekai.Mysekai.ActionButton.SelectFixtureHeadUpDisplayPresenter _selectFixtureHeadUpDisplayPresenter;

		private bool _isAnimationSkip;

		public void Setup(ScreenLayerMysekaiSketchView view)
		{
			_view = view;
			SetupModel();
			SetupView();
			SetupCollisionAction();
			_selectFixtureHeadUpDisplayPresenter = new global::Sekai.Mysekai.ActionButton.SelectFixtureHeadUpDisplayPresenter(_view.SelectFixtureHeadUpDisplayView);
			_selectFixtureHeadUpDisplayPresenter.SetupSelectFixtureHeadUpDisplay();
		}

		public void Update()
		{
			_selectFixtureHeadUpDisplayPresenter.Update();
		}

		public void ShowNotTargetFixtureSubWindow(global::System.Action onClose = null)
		{
			ScreenLayerMysekaiSketchView view = _view;
			string description = global::Sekai.WordingManager.Get("MSG_MYSEKAI_SKETCH_HAS_NOT_FIXTURE");
			view.OpenSketchResultSubWindowDialog(description, onClose);
		}

		private void SetupModel()
		{
			_model = new ScreenLayerMysekaiSketchModel();
			_model.Setup();
		}

		private void SetupView()
		{
			_view.Setup(OnClickSketchButton, OnClickChangeTargetLeft, OnClickChangeTargetRight, OnSketchingTapScreen);
			MysekaiItemModel itemModel = _model._itemModel;
			_view.SetWhiteBluePrintCount(itemModel.Quantity);
		}

		private void OnSketchingTapScreen()
		{
			_isAnimationSkip = true;
		}

		private void SetupCollisionAction()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.SetupCollisionEvent(OnEnterCollisionFixture, OnExitCollisionObject);
		}

		private void OnClickSketchButton(global::Sekai.UserResource resource)
		{
			ScreenLayerMysekaiSketchModel model = _model;
			ScreenLayerMysekaiSketchPresenter screenLayerMysekaiSketchPresenter = this;
			if (model._itemModel.Quantity > 0)
			{
				if (model.FixtureControllers.IsNullOrEmpty())
				{
					return;
				}
				if (resource == null)
				{
					throw new global::System.NullReferenceException();
				}
				FixtureController currentTarget = _model.FixtureControllers.FirstOrDefault((FixtureController x) => x.FixtureId == screenLayerMysekaiSketchPresenter._model.CurrentSelectFixtureID);
				if (SketchUtility.IsFixtureCanSketch(currentTarget.FixtureId, out var outBlueprint))
				{
					if (!SketchUtility.HasTargetBluePrint(outBlueprint.id))
					{
						global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.MysekaiSketchDialog>(global::Sekai.DialogType.MysekaiSketchDialog, () =>
						{
							screenLayerMysekaiSketchPresenter.OnExecuteSketch(currentTarget).Forget();
						}, null).Setup(global::Sekai.WordingManager.Get("MSG_MYSEKAI_SKETCH_CONFIRM"), resource).Forget();
					}
					else
					{
						_view.OpenSketchResultSubWindowDialog(global::Sekai.WordingManager.Get("MSG_MYSEKAI_SKETCH_HAD_BLUE_PRINT"));
					}
				}
				else
				{
					_view.OpenSketchResultSubWindowDialog(global::Sekai.WordingManager.Get("MSG_MYSEKAI_SKETCH_SPECIAL_FIXTURE"));
				}
			}
			else
			{
				SketchUtility.ShowBluePrintEmptyDialogIfNeed();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask OnExecuteSketch(FixtureController target)
		{
			SetUIView(enable: false);
			MysekaiMissionUtility.SetNoticeWait(isWait: true);
			try
			{
				await SketchUtility.ExecutePostUserMysekaiSketchApi(target.FixtureId, (int mysekaiBlueprintId) =>
				{
					OnSuccessApi(target, mysekaiBlueprintId).Forget();
				}, OnCancel);
			}
			catch (global::System.Exception ex)
			{
				if (ex is global::Sekai.Service.ServiceException)
				{
					MysekaiMissionUtility.SetNoticeWait(isWait: false);
					global::CP.LogUtility.LogException(ex);
					global::Sekai.ScreenManager.Instance.Show1ButtonDialog<global::Sekai.Common1ButtonDialog>(global::Sekai.DialogType.Common1ButtonDialog, "MSG_ERROR_TO_HOME", "WORD_OK", MysekaiUtility.TransitionToOutGame, global::Sekai.DisplayLayerType.Layer_Overlay);
					return;
				}
				throw ex;
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask OnSuccessApi(FixtureController target, int sketchTargetBpId)
		{
			await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(0.30000001192092896));
			FieldCamera fieldCamera = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera;
			CameraStateType currentState = fieldCamera.CurrentState;
			FieldCamera fieldCamera2 = fieldCamera;
			CameraStateType defaultState = currentState;
			fieldCamera2.ChangeState(CameraStateType.ZoomPlayer);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.ChangeState(PlayerActionState.Sketch);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.ActionData.SetInterceptFlag(flag: false);
			ScreenLayerMysekaiSketchView view = _view;
			_isAnimationSkip = false;
			view.SetActiveScreenButton(isActive: true);
			await global::Cysharp.Threading.Tasks.UniTask.WhenAny(global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(2.0)), global::Cysharp.Threading.Tasks.UniTask.WaitUntil(() => _isAnimationSkip));
			_view.SetActiveScreenButton(isActive: false);
			_view.SetEnableSketchButton(enable: false);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.ActionData.SetInterceptFlag(flag: true);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.ChangeState(PlayerActionState.Idle);
			MysekaiMissionUtility.SetNoticeWait(isWait: false);
			await SketchUtility.ShowSketchResultDialog(sketchTargetBpId, () =>
			{
				SetUIView(enable: true);
			});
			UpdateInfo(null);
			fieldCamera.ChangeState(defaultState);
			await global::Cysharp.Threading.Tasks.UniTask.Delay(global::System.TimeSpan.FromSeconds(0.30000001192092896));
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.PlayerAvatarView.ClearAvatarItem();
		}

		private void OnCancel()
		{
			SetUIView(enable: true);
		}

		private void SetUIView(bool enable)
		{
			MysekaiUtility.EnableJoyStick(enable);
			ScreenLayerMysekaiSketchView view;
			float toAlpha;
			if (enable)
			{
				global::Sekai.HeaderUtility.ShowBackUIScreen();
				view = _view;
				toAlpha = 1f;
			}
			else
			{
				global::Sekai.HeaderUtility.HideBackUIScreen();
				view = _view;
				toAlpha = 0f;
			}
			view.ScreenFade(toAlpha, 0.2f);
		}

		private void OnClickChangeTargetLeft()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> fixtureControllers = _model.FixtureControllers;
			int num = fixtureControllers.FindIndex((FixtureController x) => x.FixtureId == _model.CurrentSelectFixtureID);
			if (num != -1)
			{
				FixtureController fixtureController = fixtureControllers[(num + -1 < 0) ? (fixtureControllers.Count + -1) : (num + -1)];
				_model.SetCurrentSelectFixtureID(fixtureController.FixtureId);
				_view.ChangeTarget(fixtureController);
				_selectFixtureHeadUpDisplayPresenter.ChangeSelectSketchFixture(fixtureController, isSwitch: true);
			}
		}

		private void OnClickChangeTargetRight()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> fixtureControllers = _model.FixtureControllers;
			int num = fixtureControllers.FindIndex((FixtureController x) => x.FixtureId == _model.CurrentSelectFixtureID);
			if (num != -1)
			{
				FixtureController fixtureController = fixtureControllers[(num + 1 < fixtureControllers.Count) ? (num + 1) : 0];
				_model.SetCurrentSelectFixtureID(fixtureController.FixtureId);
				_view.ChangeTarget(fixtureController);
				_selectFixtureHeadUpDisplayPresenter.ChangeSelectSketchFixture(fixtureController, isSwitch: true);
			}
		}

		private void UpdateInfo(FixtureController target)
		{
			FixtureController target2 = _model.FixtureControllers.FirstOrDefault((FixtureController x) => x.FixtureId == _model.CurrentSelectFixtureID);
			_model.UpdateWhiteBlueprintCount();
			MysekaiItemModel itemModel = _model._itemModel;
			_view.SetWhiteBluePrintCount(itemModel.Quantity);
			_view.ChangeTarget(target2);
			_selectFixtureHeadUpDisplayPresenter.ChangeSelectSketchFixture(target2, isSwitch: false);
		}

		private void OnEnterCollisionFixture(ICollisionObject obj)
		{
			if (obj.CollisionType == MysekaiCollisionType.Fixture)
			{
				UpdateTarget();
			}
		}

		private void OnExitCollisionObject(ICollisionObject obj)
		{
			if (obj.CollisionType == MysekaiCollisionType.Fixture)
			{
				UpdateTarget();
			}
		}

		private void UpdateTarget()
		{
			_model.UpdateFixtureControllers(SketchUtility.GetCollideFixtureControllers());
			bool flag = _model.FixtureControllers.IsNullOrEmpty();
			ScreenLayerMysekaiSketchModel model = _model;
			if (flag)
			{
				model.SetCurrentSelectFixtureID(0);
				_view.HideSketch();
				_view.SetActiveChangeTargetButton(isActive: false);
				_selectFixtureHeadUpDisplayPresenter.ResetFollowTarget();
			}
			else
			{
				FixtureController fixtureController = model.FixtureControllers.First();
				_model.SetCurrentSelectFixtureID(fixtureController.FixtureId);
				_view.ChangeTarget(fixtureController);
				_selectFixtureHeadUpDisplayPresenter.ChangeSelectSketchFixture(fixtureController, isSwitch: false);
				_view.ShowSketch();
				global::System.Collections.Generic.List<global::Sekai.Mysekai.FixtureController> fixtureControllers = _model.FixtureControllers;
				_view._sketchSelectorIcon.SetActiveChangeTargetButton(fixtureControllers.Count > 1);
			}
		}

		public void Dispose()
		{
			_view.HideSketch();
			_view.Dispose();
			ScreenLayerMysekaiSketchModel model = _model;
			model.SetCurrentSelectFixtureID(0);
			model.UpdateFixtureControllers(null);
		}
	}
}
