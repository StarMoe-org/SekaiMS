using System;
using CP;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class ScreenLayerMysekaiSketch : global::Sekai.ScreenLayer
	{
		[global::UnityEngine.SerializeField]
		private ScreenLayerMysekaiSketchView _view;

		private ScreenLayerMysekaiSketchPresenter _presenter;

		protected override void OnBoot(global::Sekai.ScreenLayer.BootArgBase bootArgBase)
		{
			BootProcess(bootArgBase);
			MysekaiUtility.HideMysekaiMultiplayUI();
		}

		private void BootProcess(global::Sekai.ScreenLayer.BootArgBase _)
		{
			_view.LoadSketchLogoImage();
			ScreenBootDone();
		}

		protected override void OnInitComponent()
		{
			global::Sekai.ScreenManager instance = global::Sekai.ScreenManager.Instance;
			global::System.Delegate obj = global::System.Delegate.Combine(instance.OnExecuteBackKeyProcess, new global::System.Action(OnBackKey));
			if (obj is not null)
			{
				if (!(obj is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
				instance.OnExecuteBackKeyProcess = obj as global::System.Action;
				if (!(obj is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				instance.OnExecuteBackKeyProcess = null;
			}
			_presenter = new ScreenLayerMysekaiSketchPresenter();
			_presenter.Setup(_view);
			if (SketchUtility.HasSketchAbleFixtureAtCurrentSite())
			{
				SketchUtility.ShowBluePrintEmptyDialogIfNeed();
			}
			else
			{
				_presenter.ShowNotTargetFixtureSubWindow(SketchUtility.ShowBluePrintEmptyDialogIfNeed);
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.ChangeSubState(PlayerActionState.Sketch);
		}

		protected override void OnScreenStart()
		{
		}

		protected override void OnFinishStartAnimation()
		{
		}

		private void Update()
		{
			_presenter?.Update();
		}

		public override void OnWillExit()
		{
			ScreenWillExitDone();
			global::Sekai.ScreenManager instance = global::Sekai.ScreenManager.Instance;
			global::System.Delegate obj = global::System.Delegate.Remove(instance.OnExecuteBackKeyProcess, new global::System.Action(OnBackKey));
			if (obj is not null)
			{
				if (!(obj is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
				instance.OnExecuteBackKeyProcess = obj as global::System.Action;
				if (!(obj is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				instance.OnExecuteBackKeyProcess = null;
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.ChangeState(GameStateType.Normal);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.ChangeState(PlayerActionState.Idle);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.ChangeSubState(PlayerActionState.None);
			MysekaiUtility.ShowMysekaiMultiplayUI();
		}

		protected override void OnExitStart()
		{
		}

		protected override void OnExited()
		{
			_presenter.Dispose();
			global::Sekai.ScreenManager.Instance.OnBackUIScreenOverride = null;
		}

		protected override void OnExitScene()
		{
			_presenter.Dispose();
		}

		private void OnBackKey()
		{
			global::Sekai.ScreenManager.Instance.BackUIScreen();
		}
	}
}
