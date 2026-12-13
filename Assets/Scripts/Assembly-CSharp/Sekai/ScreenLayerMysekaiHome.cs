using System;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Mysekai;
using Sekai.Mysekai.ActionButton;
using Sekai.Mysekai.Multi;
using UnityEngine;

namespace Sekai
{
	public class ScreenLayerMysekaiHome : ScreenLayer
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.ScreenLayerMysekaiHomeView _view;

		private global::Sekai.Mysekai.ScreenLayerMysekaiHomePresenter _presenter;

		private global::Sekai.Mysekai.ScreenLayerMysekaiHomeBootData _bootData;

		public global::Sekai.Mysekai.MysekaiCustomButton EditButton => _view.EditButton;

		public global::Sekai.Mysekai.MysekaiCustomButton MapButton => _view.MapButton;

		protected override void OnBoot(BootArgBase bootArg)
		{
			if (bootArg != null && bootArg is global::Sekai.Mysekai.ScreenLayerMysekaiHomeBootData)
			{
				_bootData = bootArg as global::Sekai.Mysekai.ScreenLayerMysekaiHomeBootData;
			}
			SetupMultiPlayConfig();
			_presenter = new global::Sekai.Mysekai.ScreenLayerMysekaiHomePresenter(_view, _bootData);
			ScreenBootDone();
		}

		private void SetupBootData(global::Sekai.Mysekai.ScreenLayerMysekaiHomeBootData bootData)
		{
			if (bootData != null)
			{
				_bootData = bootData;
			}
		}

		protected override void OnInitComponent()
		{
		}

		protected override void OnScreenStart()
		{
			_presenter.Initialize();
		}

		protected override void OnFinishStartAnimation()
		{
			if (!global::Sekai.Mysekai.HomeSitePerformExecutor.IsExecuting())
			{
				global::Sekai.Mysekai.HomeSitePerformExecutor.PlayHomeSitePerformAsync(this.GetCancellationTokenOnDestroy()).Forget();
			}
		}

		private void Update()
		{
			_presenter?.Update();
		}

		public override void OnWillExit()
		{
			ScreenWillExitDone();
		}

		protected override void OnExitStart()
		{
		}

		protected override void OnExited()
		{
			_presenter.Dispose();
		}

		protected override void OnExitScene()
		{
			_presenter.Dispose();
		}

		private void SetupMultiPlayConfig()
		{
			if (global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.Exsits && !global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.HasContext(global::Sekai.Mysekai.MysekaiContextType.Birthday))
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendPlayerStatusIconType(global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.None);
				global::Sekai.Mysekai.MysekaiUtility.ShowMysekaiMultiplayUI();
			}
		}

		public global::Sekai.Mysekai.ActionButton.MysekaiActionButtonBase GetButtonView(global::Sekai.Mysekai.PlayerActionButtonType actionButtonType)
		{
			return _presenter.GetButtonView(actionButtonType);
		}

		public void ResetHUDFollowTarget()
		{
			_presenter.ResetHUDFollowTarget();
		}

		public void RemoveUnusedShowActionButtonStack()
		{
			_presenter.RemoveUnusedShowActionButtonStack();
		}

		public global::System.Action GetAction(global::Sekai.Mysekai.PlayerActionButtonType actionButtonType)
		{
			return _presenter.GetAction(actionButtonType);
		}

		public void SetOnClickBackButton(global::System.Action backButtonAction)
		{
			_view.SetOnClickBackButton(backButtonAction);
		}

		public void SetOnClickEndBirthdayPartyButton(global::System.Action action)
		{
			_view.SetOnClickEndBirthdayPartyButton(action);
		}

		public void UpdateUI()
		{
			_view.ShowUI(global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner());
		}

		public void HideUI()
		{
			_view.HideUI();
		}

		public (global::Sekai.Mysekai.PlayerActionButtonType actionButtonType, global::Sekai.Mysekai.MysekaiUniqueID uid) GetCurrentActionButtonType()
		{
			return _presenter.GetCurrentActionButtonType();
		}

		public void RegisterBackKeyProcess()
		{
			_presenter.RegisterBackKeyProcess();
		}
	}
}
