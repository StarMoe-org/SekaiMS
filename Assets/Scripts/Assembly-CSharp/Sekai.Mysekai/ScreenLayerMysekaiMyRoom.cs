using System;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.Mysekai.ActionButton;
using Sekai.Mysekai.Multi;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class ScreenLayerMysekaiMyRoom : global::Sekai.ScreenLayer
	{
		[global::UnityEngine.SerializeField]
		private ScreenLayerMysekaiMyRoomView _view;

		private ScreenLayerMysekaiMyRoomPresenter _presenter;

		private global::Sekai.ScreenLayerMysekaiMyRoomBootData _bootData;

		public global::Sekai.UI.CustomButton EditButton => _view._editModeButton.Button;

		public MysekaiMissionHomePanel MissionPanel => _view._menuUIContent.MissionPanel;

		protected override void OnBoot(global::Sekai.ScreenLayer.BootArgBase bootArgBase)
		{
			if (bootArgBase != null && bootArgBase is global::Sekai.ScreenLayerMysekaiMyRoomBootData)
			{
				_bootData = bootArgBase as global::Sekai.ScreenLayerMysekaiMyRoomBootData;
			}
			if (global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.Exsits)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendPlayerStatusIconType(global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.None);
				MysekaiUtility.ShowMysekaiMultiplayUI();
			}
			_presenter = new ScreenLayerMysekaiMyRoomPresenter(_view, _bootData);
			ScreenBootDone();
		}

		private void SetupBootData(global::Sekai.ScreenLayerMysekaiMyRoomBootData bootData)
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
			UpdateSiteLevelIfNeeded().Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask UpdateSiteLevelIfNeeded()
		{
			if (!RoomSitePerformExecutor.IsExecuting)
			{
				await RoomSitePerformExecutor.PlayRoomSiteExpansionPerformAsync();
			}
		}

		private void Update()
		{
			_presenter.Update();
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

		public global::Sekai.Mysekai.ActionButton.MysekaiActionButtonBase GetButtonView(PlayerActionButtonType actionButtonType)
		{
			return _presenter.GetButtonView(actionButtonType);
		}

		public void RemoveUnusedShowActionButtonStack()
		{
			_presenter.RemoveUnusedShowActionButtonStack();
		}

		public global::System.Action GetAction(PlayerActionButtonType actionButtonType)
		{
			return _presenter.GetAction(actionButtonType);
		}

		public void HideUI()
		{
			_view.HideUI();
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

		public (PlayerActionButtonType actionButtonType, MysekaiUniqueID uid) GetCurrentActionButtonType()
		{
			return _presenter.GetCurrentActionButtonType();
		}

		public void RegisterBackKeyProcess()
		{
			_presenter.RegisterBackKeyProcess();
		}
	}
}
