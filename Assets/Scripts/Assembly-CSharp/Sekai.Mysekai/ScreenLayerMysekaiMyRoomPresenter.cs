using System;
using System.Linq;
using CP;
using Sekai.Mysekai.ActionButton;
using Sekai.Mysekai.Event;


namespace Sekai.Mysekai
{
	public class ScreenLayerMysekaiMyRoomPresenter
	{
		private global::Sekai.Mysekai.ActionButton.MysekaiActionButtonsPresenter _mysekaiActionButtonsPresenter;

		private ScreenLayerMysekaiMyRoomView _screenView;

		private ScreenLayerMysekaiMyRoomModel _model;

		private global::System.Action _onClickEditMode;

		public ScreenLayerMysekaiMyRoomPresenter(ScreenLayerMysekaiMyRoomView screenView, global::Sekai.ScreenLayerMysekaiMyRoomBootData bootData)
		{
			SetupModel();
			SetupView(screenView);
			_onClickEditMode = bootData.OnOpenSiteEditMode;
			SetupPresenter(screenView);
			if (!global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.HasContext(MysekaiContextType.Birthday))
			{
				RegisterBackKeyProcess();
			}
		}

		public void Update()
		{
			_mysekaiActionButtonsPresenter.Update();
		}

		private void SetupPresenter(ScreenLayerMysekaiMyRoomView screenView)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.IsDashMode = false;
			_mysekaiActionButtonsPresenter = new global::Sekai.Mysekai.ActionButton.MysekaiActionButtonsPresenter(screenView.ActionButtonsView, screenView.SelectFixtureHeadUpDisplayView);
			_mysekaiActionButtonsPresenter.Setup();
		}

		private void SetupModel()
		{
			_model = new ScreenLayerMysekaiMyRoomModel();
		}

		private void SetupView(ScreenLayerMysekaiMyRoomView screenView)
		{
			_screenView = screenView;
			_screenView.Setup(_model, ChangeSite, OnClickEditMode, OnShowEntryDetail, OnChangeReviewStatus);
		}

		public void Initialize()
		{
			SetupCollisionAction();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.ObjectCollisionManager>.Instance.ForceUpdate();
		}

		private void SetupCollisionAction()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.SetupCollisionEvent(OnEnterCollisionObject, OnExitCollisionObject);
		}

		private void SetupCallback(global::Sekai.ScreenLayerMysekaiMyRoomBootData bootData)
		{
			_onClickEditMode = bootData.OnOpenSiteEditMode;
		}

		private void ChangeSite()
		{
			global::Sekai.Mysekai.Event.ChangeSiteEventData eventData = new global::Sekai.Mysekai.Event.ChangeSiteEventData(global::Sekai.MysekaiSiteType.first_floor, global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.SiteEnvironmentManager>.Instance.CurrentPhenomenaId);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.ChangeSite, eventData);
		}

		public void Dispose()
		{
			_mysekaiActionButtonsPresenter.Dispose();
			if (!global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.HasContext(MysekaiContextType.Birthday))
			{
				global::Sekai.ScreenManager instance = global::Sekai.ScreenManager.Instance;
				global::System.Delegate obj = global::System.Delegate.Remove(instance.OnExecuteMysekaiBackKeyProcess, new global::System.Action(MysekaiUtility.OnBackKey));
				if (obj is not null && !(obj is global::System.Action))
				{
					throw new global::System.InvalidCastException();
				}
				instance.OnExecuteMysekaiBackKeyProcess = obj as global::System.Action;
			}
			_onClickEditMode = null;
		}

		public void RegisterBackKeyProcess()
		{
			global::Sekai.ScreenManager instance = global::Sekai.ScreenManager.Instance;
			global::System.Delegate obj = global::System.Delegate.Combine(instance.OnExecuteMysekaiBackKeyProcess, new global::System.Action(MysekaiUtility.OnBackKey));
			if (obj is not null && !(obj is global::System.Action))
			{
				throw new global::System.InvalidCastException();
			}
			instance.OnExecuteMysekaiBackKeyProcess = obj as global::System.Action;
		}

		private void OnClickEditMode()
		{
			_onClickEditMode?.Invoke();
		}

		private void OnShowEntryDetail()
		{
			
		}

		private void OnChangeReviewStatus()
		{
			_model.ChangeReviewStatus();
			_screenView.ReviewStatusChanged();
		}

		private void OnEnterCollisionObject(ICollisionObject collisionObject)
		{
			_mysekaiActionButtonsPresenter.AddShowButtonStack(collisionObject);
		}

		private void OnExitCollisionObject(ICollisionObject collisionObject)
		{
			if (MysekaiTutorialManager.IsTutorial)
			{
				MysekaiTutorialUtility.NavigationIconReset();
			}
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.HasContext(MysekaiContextType.Birthday))
			{
				MysekaiTutorialUtility.NavigationIconReset();
			}
			_mysekaiActionButtonsPresenter.RemoveShowButtonStack(collisionObject);
		}

		public global::Sekai.Mysekai.ActionButton.MysekaiActionButtonBase GetButtonView(PlayerActionButtonType actionButtonType)
		{
			return _mysekaiActionButtonsPresenter.GetButtonView(actionButtonType);
		}

		public void RemoveUnusedShowActionButtonStack()
		{
			_mysekaiActionButtonsPresenter.RemoveUnusedShowButtonStack();
		}

		public global::System.Action GetAction(PlayerActionButtonType actionButtonType)
		{
			return _mysekaiActionButtonsPresenter.GetAction(actionButtonType);
		}

		public (PlayerActionButtonType actionButtonType, MysekaiUniqueID uid) GetCurrentActionButtonType()
		{
			return _mysekaiActionButtonsPresenter.OnShowButtonStack.LastOrDefault();
		}
	}
}
