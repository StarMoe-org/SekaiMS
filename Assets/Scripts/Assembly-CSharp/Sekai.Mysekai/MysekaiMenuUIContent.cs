using System;
using CP;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Sekai.Extensions;
using Sekai.Mysekai.Multi;

using Sekai.Mysekai.Site;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiMenuUIContent : global::UnityEngine.MonoBehaviour
	{
		public class ContentData
		{
			public readonly bool ShouldShowHeader;

			public readonly string HeaderTitle;

			public readonly global::UnityEngine.Color HeaderIconColor;

			public readonly bool ShouldShowLeaveButton;

			public readonly string LeaveConfirmMessage;

			public bool ShowsSiteMapButton { get; }

			public bool IsMysekaiOwner { get; }

			public global::System.Action OnChangeSite { get; }

			public global::System.Action OnEnableUI { get; }

			public global::System.Action OnDisableUI { get; }

			public ContentData(global::System.Action onChangeSite, bool showsSiteMapButton, bool isMysekaiOwner = true, string mysekaiUserName = null, global::System.Action onEnableUI = null, global::System.Action onDisableUI = null)
			{
				ShowsSiteMapButton = showsSiteMapButton;
				IsMysekaiOwner = isMysekaiOwner;
				OnChangeSite = onChangeSite;
				OnEnableUI = onEnableUI;
				OnDisableUI = onDisableUI;
				ShouldShowHeader = !isMysekaiOwner;
				HeaderTitle = string.Format(global::Sekai.WordingManager.Get("MSG_OTHER_MYSEKAI_NAME"), mysekaiUserName);
				global::UnityEngine.Color cOLOR_BASE_GN = global::Sekai.ColorUtility.COLOR_BASE_GN;
				ShouldShowLeaveButton = !isMysekaiOwner;
				HeaderIconColor = cOLOR_BASE_GN;
				LeaveConfirmMessage = string.Format(global::Sekai.WordingManager.Get("MSG_CONFIRM_LEAVE_MYSEKAI"), mysekaiUserName);
			}

			
		}

		private const float HALF_ALPHA = 0.5f;

		private const float UI_DISPLAY_TIME_ON_TIMELINE_FIXTURE = 3f;

		[global::UnityEngine.SerializeField]
		private MysekaiCustomButton _siteMapButton;

		[global::UnityEngine.SerializeField]
		private MysekaiCustomButton _leaveMysekaiButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.HomeAreaInfo _homeAreaInfo;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _siteNameIconImage;

		[global::UnityEngine.SerializeField]
		private MysekaiCustomButton _screenShotButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _screenShotButtonCanvasGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.ScreenShotUxGenerator _screenShotUx;

		[global::UnityEngine.SerializeField]
		private MysekaiCustomButton _cameraResetButton;

		[global::UnityEngine.SerializeField]
		private MysekaiCustomButton _menuButton;

		[global::UnityEngine.SerializeField]
		private MysekaiCustomButton _uiDisableButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _uiDisableButtonCanvasGroup;

		[global::UnityEngine.SerializeField]
		private MysekaiMissionHomePanel _sekaiMissionHomePanel;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _uiDisableButtonOnPosition;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _uiDisableButtonOffPosition;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _screenShotButtonOnPosition;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _screenShotButtonOffPosition;

		[global::UnityEngine.SerializeField]
		private global::Sekai.EventBreakTimeController _eventBreakTimeController;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _backButton;

		private ContentData _contentData;

		private global::DG.Tweening.Sequence _onScreenShotModeTween;

		private global::DG.Tweening.Sequence _uiDisableOnScreenShotModeTween;

		private bool _isShowUI;

		private OnUIScreenShotModeEventData.SituationType _situationType;

		private static TutorialSetupHomeButtonEventData _cachedHomeButtonEvent;

		public MysekaiCustomButton MapButton => _siteMapButton;

		public MysekaiMissionHomePanel MissionPanel => _sekaiMissionHomePanel;

		public static bool TutorialEnableMap
		{
			get
			{
				TutorialSetupHomeButtonEventData cachedHomeButtonEvent = _cachedHomeButtonEvent;
				if (cachedHomeButtonEvent != null)
				{
					if (!cachedHomeButtonEvent.IsOverwrite)
					{
						return MysekaiTutorialUtility.CanUseTutorialSiteMapButton();
					}
					return cachedHomeButtonEvent.EnableMap;
				}
				return MysekaiTutorialUtility.CanUseTutorialSiteMapButton();
			}
		}

		public static bool TutorialEnableMission
		{
			get
			{
				TutorialSetupHomeButtonEventData cachedHomeButtonEvent = _cachedHomeButtonEvent;
				if (cachedHomeButtonEvent != null)
				{
					if (!cachedHomeButtonEvent.IsOverwrite)
					{
						return MysekaiTutorialUtility.CanUseTutorialMissionPanel();
					}
					return cachedHomeButtonEvent.VisibleMission;
				}
				return MysekaiTutorialUtility.CanUseTutorialMissionPanel();
			}
		}

		public static bool TutorialEnableEdit
		{
			get
			{
				TutorialSetupHomeButtonEventData cachedHomeButtonEvent = _cachedHomeButtonEvent;
				if (cachedHomeButtonEvent != null)
				{
					if (!cachedHomeButtonEvent.IsOverwrite)
					{
						return MysekaiTutorialUtility.CanUseTutorialSiteEditButton();
					}
					return cachedHomeButtonEvent.VisibleEdit;
				}
				return MysekaiTutorialUtility.CanUseTutorialSiteEditButton();
			}
		}

		public void Setup(ContentData contentData)
		{
			_contentData = contentData;
			RefreshMissionContent();
			global::UnityEngine.GameObject gameObject = _siteMapButton.gameObject;
			ContentData contentData2 = _contentData;
			gameObject.SetActive(contentData2.IsMysekaiOwner && contentData2.ShowsSiteMapButton);
			_leaveMysekaiButton.gameObject.SetActive(_contentData.ShouldShowLeaveButton);
			global::UnityEngine.GameObject gameObject2 = _siteMapButton.gameObject;
			ContentData contentData3 = _contentData;
			gameObject2.SetActive(contentData3.IsMysekaiOwner && contentData3.ShowsSiteMapButton);
			_homeAreaInfo.gameObject.SetActive(_contentData.ShouldShowHeader);
			ContentData contentData4 = _contentData;
			_homeAreaInfo.SetAreaName(contentData4.HeaderTitle);
			_homeAreaInfo.FadeIn();
			ContentData contentData5 = _contentData;
			_siteNameIconImage.color = contentData5.HeaderIconColor;
			_leaveMysekaiButton.Button.RemoveAllAndAddListener(OnClickLeaveMysekai);
			_siteMapButton.Button.RemoveAllAndAddListener(OnClickSiteMap);
			_screenShotButton.Button.RemoveAllAndAddListener(OnClickScreenShotButton);
			_menuButton.Button.RemoveAllAndAddListener(ShowMenu);
			_cameraResetButton.Button.RemoveAllAndAddListener(ResetCameraStatus);
			_sekaiMissionHomePanel.Button.RemoveAllAndAddListener(() =>
			{
				OnClickMission().Forget();
			});
			_uiDisableButton.Button.RemoveAllAndAddListener(OnClickUIDisableButton);
			_isShowUI = true;
			SetupUseTutorialUIParts();
			global::Sekai.Mysekai.Site.SiteManager instance = global::Sekai.Mysekai.Site.SiteManager.Instance;
			global::Sekai.EventBreakTimeController eventBreakTimeController = _eventBreakTimeController;
			if (instance.CurrentSiteCategory == global::Sekai.MysekaiSiteCategory.harvest)
			{
				eventBreakTimeController.Initialize();
				return;
			}
			eventBreakTimeController.HideGauge();
			_eventBreakTimeController.StopUpdate();
		}

		private void SetupUseTutorialUIParts()
		{
			if (!MysekaiTutorialManager.IsTutorial)
			{
				return;
			}
			TutorialSetupHomeButtonEventData cachedHomeButtonEvent = _cachedHomeButtonEvent;
			bool isEnable;
			if (cachedHomeButtonEvent != null)
			{
				if (!cachedHomeButtonEvent.IsOverwrite)
				{
					VisibleMissionPanel(MysekaiTutorialUtility.CanUseTutorialMissionPanel());
					isEnable = MysekaiTutorialUtility.CanUseTutorialSiteMapButton();
				}
				else
				{
					VisibleMissionPanel(cachedHomeButtonEvent.VisibleMission);
					EnableMenuButton(_cachedHomeButtonEvent.EnableMenu);
					isEnable = _cachedHomeButtonEvent.EnableMap;
				}
			}
			else
			{
				VisibleMissionPanel(MysekaiTutorialUtility.CanUseTutorialMissionPanel());
				isEnable = MysekaiTutorialUtility.CanUseTutorialSiteMapButton();
			}
			EnableSiteMap(isEnable);
		}

		public void VisibleMissionPanel(bool isVisible)
		{
			_sekaiMissionHomePanel.gameObject.SetActive(isVisible);
		}

		public void EnableSiteMap(bool isEnable)
		{
			_siteMapButton.Button.enabled = isEnable;
		}

		public void SetInteractableSiteMap(bool isInteractable)
		{
			_siteMapButton.Button.interactable = isInteractable;
		}

		public void EnableMenuButton(bool isEnable)
		{
			_menuButton.Button.enabled = isEnable;
		}

		public void SetInteractableMenuButton(bool isInteractable)
		{
			_menuButton.Button.interactable = isInteractable;
		}

		public void SetInteractableMissionButton(bool isInteractable)
		{
			_sekaiMissionHomePanel.Button.interactable = isInteractable;
		}

		public void RefreshMissionContent()
		{
			try
			{
				if (MysekaiMissionUtility.IsAllCompleted())
				{
					_sekaiMissionHomePanel.gameObject.SetActive(value: false);
					return;
				}
				MysekaiMissionViewData mysekaiMissionViewData = MysekaiMissionUtility.CreateRecommendViewData();
				if (mysekaiMissionViewData != null)
				{
					if (MysekaiMissionUtility.IsChildMissionAllAchieved() && global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiNormalMissionSheet.mysekaiNormalMissionSheetId == global::Sekai.ClientConfig.Mysekai.MissionSecretShop)
					{
						
					}
					_sekaiMissionHomePanel.UpdateContent(mysekaiMissionViewData, MysekaiMissionUtility.IsChildMissionReceiveAvailable());
				}
				else
				{
					_sekaiMissionHomePanel.gameObject.SetActive(value: false);
				}
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		private void OnClickSiteMap()
		{
			CloseMultiplayUIAllSelectorAndShowButtonList();
			global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.MysekaiSiteMap);
		}

		private void ShowMenu()
		{
			global::Sekai.DialogUtility.ShowMysekaiMenu(_contentData.OnChangeSite).Forget();
		}

		private void ResetCameraStatus()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ResetCameraSetting();
		}

		private async global::Cysharp.Threading.Tasks.UniTask OnClickMission()
		{
			CloseMultiplayUIAllSelectorAndShowButtonList();
			await HarvestUserDataManager.Instance.WaitHarvestSync();
			global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.MysekaiMission);
		}

		private void OnClickScreenShotButton()
		{
			global::UnityEngine.Camera viewCamera = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ViewCamera;
			if (viewCamera == null)
			{
				global::CP.LogUtility.LogError("fieldViewCameraが存在しません");
			}
			else
			{
				global::Sekai.MysekaiScreenShotUtility.OnClickScreenShotButton(viewCamera, _screenShotUx, this.GetCancellationTokenOnDestroy());
			}
		}

		private void OnClickLeaveMysekai()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendPlayerStatusIconType(global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.LeaveMysekai);
			MysekaiLeaveConfirmDialog.Show(_contentData.LeaveConfirmMessage, () =>
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.JoinMysekai().Forget();
			}, () =>
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendPlayerStatusIconType(global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.None);
			});
		}

		private void OnClickUIDisableButton()
		{
			global::System.Action action;
			if (!_isShowUI)
			{
				MysekaiUtility.ResetScreenShotMode();
				action = _contentData.OnEnableUI;
				if (action == null)
				{
					return;
				}
			}
			else
			{
				MysekaiUtility.SetScreenShotMode(OnUIScreenShotModeEventData.SituationType.Menu);
				action = _contentData.OnDisableUI;
				if (action == null)
				{
					return;
				}
			}
			action();
		}

		public static void CacheHomeButtonEvent(TutorialSetupHomeButtonEventData data)
		{
			_cachedHomeButtonEvent = data;
		}

		public static void ResetCachedButtonEvent()
		{
			_cachedHomeButtonEvent = null;
		}

		private void OnReceiveTutorialSetupHomeButton(MysekaiEventDataBase eventDataBase)
		{
			if (eventDataBase != null && eventDataBase is TutorialSetupHomeButtonEventData)
			{
				TutorialSetupHomeButtonEventData tutorialSetupHomeButtonEventData = eventDataBase as TutorialSetupHomeButtonEventData;
				if (tutorialSetupHomeButtonEventData.IsOverwrite)
				{
					_cachedHomeButtonEvent = tutorialSetupHomeButtonEventData;
				}
				SetupUseTutorialUIParts();
			}
		}

		private void OnUIScreenShotButtonOnly(MysekaiEventDataBase eventData)
		{
			if (eventData == null || !(eventData is OnUIScreenShotModeEventData))
			{
				return;
			}
			OnUIScreenShotModeEventData onUIScreenShotModeEventData = eventData as OnUIScreenShotModeEventData;
			_situationType = onUIScreenShotModeEventData.Situation;
			SetCallbackUIDisableButton(onUIScreenShotModeEventData.ShowUI);
			if (_isShowUI != onUIScreenShotModeEventData.ShowUI)
			{
				_onScreenShotModeTween?.Kill();
				_uiDisableOnScreenShotModeTween?.Kill();
				_isShowUI = onUIScreenShotModeEventData.ShowUI;
				_onScreenShotModeTween = global::DG.Tweening.DOTween.Sequence();
				bool isShowUI = _isShowUI;
				global::DG.Tweening.Sequence sequence = _onScreenShotModeTween.Append(global::DG.Tweening.DOVirtual.Float(isShowUI ? 0.5f : 1f, isShowUI ? 1f : 0.5f, 0.2f, (float alpha) =>
				{
					_uiDisableButtonCanvasGroup.alpha = alpha;
					_screenShotButtonCanvasGroup.alpha = alpha;
				}));
				global::UnityEngine.Transform transform = _uiDisableButton.transform;
				global::DG.Tweening.Sequence sequence2 = global::DG.Tweening.TweenSettingsExtensions.Join(_onScreenShotModeTween, ((transform is null) ? null : (transform as global::UnityEngine.RectTransform)).DOAnchorPos(((!_isShowUI) ? _uiDisableButtonOffPosition : _uiDisableButtonOnPosition).anchoredPosition, 0.2f).SetEase(global::DG.Tweening.Ease.OutCubic));
				global::UnityEngine.Transform transform2 = _screenShotButton.transform;
				global::DG.Tweening.Sequence sequence3 = global::DG.Tweening.TweenSettingsExtensions.Join(_onScreenShotModeTween, ((transform2 is null) ? null : (transform2 as global::UnityEngine.RectTransform)).DOAnchorPos(((!_isShowUI) ? _screenShotButtonOffPosition : _screenShotButtonOnPosition).anchoredPosition, 0.2f).SetEase(global::DG.Tweening.Ease.OutCubic));
				SetCallbackOnScreenShotOnlyMode();
				if (_isShowUI)
				{
					MysekaiUtility.ShowMysekaiMultiplayUI();
				}
				else
				{
					MysekaiUtility.HideMysekaiOwnerProfileButton();
				}
			}
		}

		private void SetCallbackUIDisableButton(bool shows)
		{
			OnUIScreenShotModeEventData.SituationType situationType = _situationType;
			MysekaiCustomButton uiDisableButton = _uiDisableButton;
			global::Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener(onClick: ((uint)situationType >> 1 << 1 != 2) ? new global::System.Action(OnClickUIDisableButton) : ((global::System.Action)(() =>
			{
				MysekaiMenuUIContent mysekaiMenuUIContent = this;
				bool flag = shows;
				mysekaiMenuUIContent.SetCallbackUIDisableButton(!flag);
				mysekaiMenuUIContent.ShowScreenShotButtonOnUIDisabled(!flag);
			})), self: uiDisableButton.Button);
		}

		private void SetCallbackOnScreenShotOnlyMode()
		{
			if (_isShowUI)
			{
				_uiDisableOnScreenShotModeTween?.Kill();
				global::DG.Tweening.Sequence sequence = _onScreenShotModeTween.AppendCallback(() =>
				{
					_uiDisableButtonCanvasGroup.ignoreParentGroups = false;
					_screenShotButtonCanvasGroup.ignoreParentGroups = false;
				});
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.Gesture, OnReceiveGestureInput);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.JoyStick, OnReceiveJoyStickInput);
			}
			else
			{
				_uiDisableButtonCanvasGroup.ignoreParentGroups = true;
				_screenShotButtonCanvasGroup.ignoreParentGroups = true;
				_uiDisableOnScreenShotModeTween = global::DG.Tweening.DOTween.Sequence();
				global::DG.Tweening.Sequence sequence2 = _uiDisableOnScreenShotModeTween.SetDelay(3f);
				UIDisableTweenOnScreenShotButtonOnly();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.Gesture, OnReceiveGestureInput);
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.JoyStick, OnReceiveJoyStickInput);
			}
		}

		private void OnReceiveGestureInput(MysekaiEventDataBase data)
		{
			if (data != null && data is GestureEventData && (data as GestureEventData).State == InputState.BEGAN)
			{
				SetCallbackUIDisableButton(shows: true);
				ShowScreenShotButtonOnUIDisabled(show: true);
			}
		}

		private void OnReceiveJoyStickInput(MysekaiEventDataBase data)
		{
			if (data != null && data is JoyStickEventData && (data as JoyStickEventData).State == InputState.BEGAN)
			{
				SetCallbackUIDisableButton(shows: true);
				ShowScreenShotButtonOnUIDisabled(show: true);
			}
		}

		private void SwitchScreenShotButtonOnUIDisabled(bool show)
		{
			SetCallbackUIDisableButton(show);
			ShowScreenShotButtonOnUIDisabled(show);
		}

		private void ShowScreenShotButtonOnUIDisabled(bool show)
		{
			_uiDisableOnScreenShotModeTween?.Kill();
			_uiDisableOnScreenShotModeTween = global::DG.Tweening.DOTween.Sequence();
			global::DG.Tweening.Sequence sequence = global::DG.Tweening.TweenSettingsExtensions.Append(_uiDisableOnScreenShotModeTween, global::DG.Tweening.DOVirtual.Float(_uiDisableButtonCanvasGroup.alpha, (!show) ? 0f : 0.5f, 0.2f, (float alpha) =>
			{
				_uiDisableButtonCanvasGroup.alpha = alpha;
				_screenShotButtonCanvasGroup.alpha = alpha;
			}));
			if (show)
			{
				global::DG.Tweening.Sequence sequence2 = _uiDisableOnScreenShotModeTween.AppendInterval(3f);
				UIDisableTweenOnScreenShotButtonOnly();
			}
		}

		private void UIDisableTweenOnScreenShotButtonOnly()
		{
			global::DG.Tweening.Sequence sequence = _uiDisableOnScreenShotModeTween.Append(global::DG.Tweening.DOVirtual.Float(0.5f, 0f, 0.2f, (float alpha) =>
			{
				_uiDisableButtonCanvasGroup.alpha = alpha;
				_screenShotButtonCanvasGroup.alpha = alpha;
			}));
			MysekaiUtility.HideMysekaiOwnerProfileButton();
		}

		private void CloseMultiplayUIAllSelectorAndShowButtonList()
		{
			global::Sekai.ScreenLayerMysekaiMultiplayUI layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<global::Sekai.ScreenLayerMysekaiMultiplayUI>(global::Sekai.MenuScreenType.MysekaiMultiplayUI);
			if (layerComponent != null)
			{
				layerComponent.CloseAllSelectorAndShowButtonList();
			}
		}

		private void OnEnable()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.AddMysekaiMissionHandler(RefreshMissionContent);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.TutorialSetupHomeButton, OnReceiveTutorialSetupHomeButton);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.OnUIScreenShotMode, OnUIScreenShotButtonOnly);
		}

		private void OnDisable()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.RemoveMysekaiMissionHandler(RefreshMissionContent);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.TutorialSetupHomeButton, OnReceiveTutorialSetupHomeButton);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.OnUIScreenShotMode, OnUIScreenShotButtonOnly);
		}

		public void HideWorldMapButton()
		{
			_siteMapButton.gameObject.SetActive(value: false);
		}

		public void ShowWorldMapButton()
		{
			_siteMapButton.gameObject.SetActive(value: true);
		}

		public void ShowBackButton()
		{
			_backButton.gameObject.SetActive(value: true);
		}

		public void HideBackButton()
		{
			_backButton.gameObject.SetActive(value: false);
		}

		public void SetOnClickBackButton(global::System.Action onClickBackButton)
		{
			_backButton.RemoveAllAndAddListener(onClickBackButton);
		}
	}
}
