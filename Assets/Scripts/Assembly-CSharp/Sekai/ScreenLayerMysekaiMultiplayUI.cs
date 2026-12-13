using System;
using System.Collections.Generic;
using CP;
using DG.Tweening;
using JetBrains.Annotations;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.Mysekai;
using Sekai.Mysekai.Multi;

using Sekai.Mysekai.Site;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class ScreenLayerMysekaiMultiplayUI : ScreenLayer
	{
		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup _canvasGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.Multi.MysekaiChatWindow _chatWindow;

		[global::UnityEngine.SerializeField]
		private VirtualLiveAvatarMotionSelector _avatarMotionSelector;

		[global::UnityEngine.SerializeField]
		private VirtualLiveStampSelector _stampSelector;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _buttonRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.MysekaiCustomButton _stampButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.MysekaiCustomButton _motionButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.MysekaiCustomButton _chatButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomInputField _chatInput;

		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.MysekaiCustomButton _ownerProfileButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _closeHeaderPosition;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _openHeaderPosition;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _closeFooterPosition;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _openFooterPosition;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _newChatIcon;

		private bool _isOpen;

		public global::Sekai.Mysekai.Multi.MysekaiChatWindow ChatWindow => _chatWindow;

		public global::System.Action<int> OnEmoteAction { get; set; }

		public global::System.Action<int> OnStampAction { get; set; }

		public global::System.Action<string> OnSpeak { get; set; }

		protected override void OnBoot(BootArgBase bootArg)
		{
			ScreenBootDone();
		}

		protected override void OnInitComponent()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayController>.Instance.SetupMultiUI(this);
			SetupAvatarMotionSelector();
			SetupStampSelector();
			SetupButtonCallBacks();
			if (ShowsProfileButton())
			{
				ShowOwnerProfileButton();
			}
			else
			{
				HideOwnerProfileButton();
			}
			_chatInput.onSubmit.AddListener(OnSubmitTalk);
			_chatInput.interactable = true;
			_chatWindow.Initialize();
			Hide();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(global::Sekai.Mysekai.MysekaiEventType.OnUIScreenShotMode, OnScreenShotOnlyMode);
		}

		private void Update()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiTutorialManager>.ExistsInstance && global::Sekai.Mysekai.MysekaiTutorialManager.IsTutorial)
			{
				return;
			}
			bool flag = ShowsFooterButton();
			bool isOpen = _isOpen;
			if (flag)
			{
				if (!isOpen)
				{
					Show();
					_isOpen = true;
					HideOwnerProfileButton();
				}
			}
			else if (isOpen)
			{
				Hide();
				_isOpen = false;
			}
		}

		private bool ShowsFooterButton()
		{
			if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.ExistsInstance && !((global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.PlayerAvatarPresenter>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.PlayerAvatarPresenter>)global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.PlayerList).IsNullOrEmpty() && ((global::System.Collections.Generic.IReadOnlyCollection<global::Sekai.Mysekai.PlayerAvatarPresenter>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.PlayerAvatarPresenter>)global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.PlayerList).Count >= 2 && (!global::Sekai.Mysekai.Site.SiteManager.IsExistInstance || global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteCategory != MysekaiSiteCategory.delivery))
			{
				if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.HasContext(global::Sekai.Mysekai.MysekaiContextType.Birthday))
				{
					return false;
				}
				// SekaiMS: the housing competition is cut, so IsCapturing()/IsVisiting() are always false and the check always passes.
				{
					global::Sekai.Mysekai.PlayerAvatarPresenter player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
					if (player != null)
					{
						global::Sekai.Mysekai.MysekaiAudienceAvatarInfo audienceAvatarInfo = player.AudienceAvatarInfo;
						bool flag;
						if (audienceAvatarInfo == null)
						{
							Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType playerStatusIconType = Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.None;
							flag = false;
							return (long)(uint)playerStatusIconType == 0L && flag;
						}
						global::Sekai.SuperVirtualLive.PlayerNotifyProperty<global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType> playerStatusIconType2 = audienceAvatarInfo.PlayerStatusIconType;
						if (playerStatusIconType2 == null)
						{
							Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType playerStatusIconType = Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.None;
							flag = false;
							return (long)(uint)playerStatusIconType == 0L && flag;
						}
						Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType value = playerStatusIconType2.Value;
						Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType? playerStatusIconType3 = null;
						playerStatusIconType3 = value;
						Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType valueOrDefault = playerStatusIconType3.GetValueOrDefault();
						flag = playerStatusIconType3.HasValue;
						return (long)(uint)valueOrDefault == 0L && flag;
					}
				}
			}
			return false;
		}

		private bool ShowsProfileButton()
		{
			if (!global::Sekai.Mysekai.MysekaiTutorialManager.IsTutorial && global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.ExistsInstance && !((global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.PlayerAvatarPresenter>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.PlayerAvatarPresenter>)global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.PlayerList).IsNullOrEmpty() && ((global::System.Collections.Generic.IReadOnlyCollection<global::Sekai.Mysekai.PlayerAvatarPresenter>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.PlayerAvatarPresenter>)global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.PlayerList).Count <= 1 && !global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner() && !global::Sekai.Mysekai.MysekaiMultiplayController.IsExhibitionMode())
			{
				global::Sekai.Mysekai.PlayerAvatarPresenter player = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player;
				if (player != null)
				{
					global::Sekai.Mysekai.MysekaiAudienceAvatarInfo audienceAvatarInfo = player.AudienceAvatarInfo;
					bool flag;
					if (audienceAvatarInfo == null)
					{
						Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType playerStatusIconType = Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.None;
						flag = false;
						return (long)(uint)playerStatusIconType == 0L && flag;
					}
					global::Sekai.SuperVirtualLive.PlayerNotifyProperty<global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType> playerStatusIconType2 = audienceAvatarInfo.PlayerStatusIconType;
					if (playerStatusIconType2 == null)
					{
						Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType playerStatusIconType = Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.None;
						flag = false;
						return (long)(uint)playerStatusIconType == 0L && flag;
					}
					Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType value = playerStatusIconType2.Value;
					Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType? playerStatusIconType3 = null;
					playerStatusIconType3 = value;
					Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType valueOrDefault = playerStatusIconType3.GetValueOrDefault();
					flag = playerStatusIconType3.HasValue;
					return (long)(uint)valueOrDefault == 0L && flag;
				}
			}
			return false;
		}

		public void SetupAvatarMotionSelector()
		{
			_avatarMotionSelector.Setup();
			_avatarMotionSelector.OnClickEmote = OnEmoteAction;
			_avatarMotionSelector.OnClose = OnCloseSelector;
		}

		private void SetupStampSelector()
		{
			_stampSelector.Setup();
			_stampSelector.OnClickStamp = OnStampAction;
			_stampSelector.OnClose = OnCloseSelector;
		}

		private void OnCloseSelector()
		{
			ScreenManager.Instance.OnExecuteBackKeyProcess = null;
			if (ShowsFooterButton())
			{
				_isOpen = true;
				Open();
			}
		}

		public void CloseAllSelectorAndShowButtonList()
		{
			ScreenManager.Instance.OnExecuteBackKeyProcess = null;
			_avatarMotionSelector.Close();
			_stampSelector.Close();
			if (ShowsFooterButton())
			{
				_isOpen = true;
				Open();
			}
		}

		private void SetupButtonCallBacks()
		{
			_stampButton.Button.RemoveAllAndAddListener(OnClickStamp);
			_motionButton.Button.RemoveAllAndAddListener(OnClickMotion);
			_chatButton.Button.RemoveAllAndAddListener(OnClickChat);
			_ownerProfileButton.Button.RemoveAllAndAddListener(OnClickPlayerDetail);
		}

		public void ToggleOwnerProfileButtonVisibility(bool showsOwnerProfileButton)
		{
			if (showsOwnerProfileButton)
			{
				ShowOwnerProfileButton();
			}
			else
			{
				HideOwnerProfileButton();
			}
		}

		private void ShowOwnerProfileButton()
		{
			_ownerProfileButton.transform.DOMove(_openHeaderPosition.position, 0.25f).SetEase(global::DG.Tweening.Ease.OutBack);
		}

		private void HideOwnerProfileButton()
		{
			_ownerProfileButton.transform.DOMove(_closeHeaderPosition.position, 0.25f).SetEase(global::DG.Tweening.Ease.OutBack);
		}

		private void OnClickStamp()
		{
			_stampSelector.Open();
			Close();
			HideOwnerProfileButton();
			ScreenManager.Instance.OnExecuteBackKeyProcess = () =>
			{
				if (ShowsFooterButton())
				{
					_isOpen = true;
					Open();
				}
				if (ShowsProfileButton())
				{
					ShowOwnerProfileButton();
				}
				else
				{
					HideOwnerProfileButton();
				}
				_stampSelector.Close();
				ScreenManager.Instance.OnExecuteBackKeyProcess = null;
			};
		}

		private void OnClickMotion()
		{
			_avatarMotionSelector.Open();
			Close();
			HideOwnerProfileButton();
			ScreenManager.Instance.OnExecuteBackKeyProcess = () =>
			{
				if (ShowsFooterButton())
				{
					_isOpen = true;
					Open();
				}
				if (ShowsProfileButton())
				{
					ShowOwnerProfileButton();
				}
				else
				{
					HideOwnerProfileButton();
				}
				_avatarMotionSelector.Close();
				ScreenManager.Instance.OnExecuteBackKeyProcess = null;
			};
		}

		private void OnClickChat()
		{
			global::Sekai.Mysekai.Multi.MysekaiChatWindow chatWindow = _chatWindow;
			if (chatWindow.Status == global::Sekai.Mysekai.Multi.MysekaiChatWindow.WindowStatus.Hide)
			{
				if (!chatWindow.HasLog)
				{
					_chatInput.ActivateInputField();
					return;
				}
				_chatWindow.Show();
				_newChatIcon.SetActive(value: false);
			}
			_chatInput.ActivateInputField();
		}

		private void Open()
		{
			global::DG.Tweening.ShortcutExtensions.DOMove(_buttonRoot, _openFooterPosition.position, 0.25f).SetEase(global::DG.Tweening.Ease.OutBack);
		}

		private void Close()
		{
			global::DG.Tweening.ShortcutExtensions.DOMove(_buttonRoot, _closeFooterPosition.position, 0.25f).SetEase(global::DG.Tweening.Ease.OutBack);
		}

		public void Hide()
		{
			_chatWindow.Hide();
			Close();
			HideOwnerProfileButton();
		}

		public void Show()
		{
			if (ShowsFooterButton())
			{
				_chatWindow.Show();
				Open();
			}
			if (ShowsProfileButton())
			{
				ShowOwnerProfileButton();
			}
			else
			{
				HideOwnerProfileButton();
			}
		}

		public void OnSubmitTalk(string message)
		{
			string text = message.Trim().Replace("\n", "");
			if (!string.IsNullOrEmpty(text))
			{
				if (NGWordChecker.CheckNGWords(text))
				{
					NGWordChecker.ShowNGWordSubWindow();
				}
				else
				{
					OnSpeak?.Invoke(text);
				}
				_chatInput.text = string.Empty;
			}
		}

		private bool ValidateMessage(string message)
		{
			return !string.IsNullOrEmpty(message);
		}

		public void AddLog(global::Sekai.ApiData.UserReportChat chatLog)
		{
			_newChatIcon.SetActive(chatLog.postedUserId != global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.userId && _chatWindow.Status == global::Sekai.Mysekai.Multi.MysekaiChatWindow.WindowStatus.Hide);
			_chatWindow.AddLog(chatLog);
		}

		public void OnClickPlayerDetail()
		{
			
			ScreenManager.Instance.PushUIScreen(MenuScreenType.OtherProfile);
			
			
		}


		

		private void OnScreenShotOnlyMode(global::Sekai.Mysekai.MysekaiEventDataBase eventData)
		{
			if (eventData != null && eventData is global::Sekai.Mysekai.OnUIScreenShotModeEventData)
			{
				global::Sekai.Mysekai.OnUIScreenShotModeEventData onUIScreenShotModeEventData = eventData as global::Sekai.Mysekai.OnUIScreenShotModeEventData;
				global::UnityEngine.CanvasGroup canvasGroup = _canvasGroup;
				global::Sekai.UI.CustomButton button;
				bool flag;
				if ((uint)onUIScreenShotModeEventData.Situation >> 1 << 1 == 2)
				{
					canvasGroup.ignoreParentGroups = true;
					button = _motionButton.Button;
					flag = false;
				}
				else
				{
					canvasGroup.ignoreParentGroups = false;
					button = _motionButton.Button;
					flag = true;
				}
				button.enabled = flag;
			}
		}

		public override void OnWillExit()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(global::Sekai.Mysekai.MysekaiEventType.OnUIScreenShotMode, OnScreenShotOnlyMode);
			base.OnWillExit();
		}
	}
}
