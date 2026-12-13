using System;
using System.Collections;
using Sekai.Extensions;
using Sekai.Scenario;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class ScenarioMenu : global::UnityEngine.MonoBehaviour
	{
		public class ViewData
		{
			public global::Sekai.Scenario.ScenarioPlayerData PlayerData { get; set; }

			public global::System.Action OnChangeAutoMode { get; }

			public global::System.Action OnChangeSkipMode { get; }

			public global::System.Action OnChangeHideUI { get; set; }

			public global::System.Action OnClickShowLog { get; }

			public global::System.Action OnClickAllSkip { get; }

			public global::System.Action OnClickConsecutivePlay { get; }

			public global::System.Action OnClickBookMark { get; }

			public global::System.Action OnClose { get; }

			public ViewData(global::Sekai.Scenario.ScenarioPlayerData playerData, global::System.Action onChangeAutoMode, global::System.Action onChangeSkipMode, global::System.Action onChangeHideUI, global::System.Action onClickShowLog, global::System.Action onClickAllSkip, global::System.Action onClickConsecutivePlay, global::System.Action onClickBookMark, global::System.Action onClose)
			{
				PlayerData = playerData;
				OnChangeAutoMode = onChangeAutoMode;
				OnChangeSkipMode = onChangeSkipMode;
				OnChangeHideUI = onChangeHideUI;
				OnClickShowLog = onClickShowLog;
				OnClickAllSkip = onClickAllSkip;
				OnClickConsecutivePlay = onClickConsecutivePlay;
				OnClickBookMark = onClickBookMark;
				OnClose = onClose;
			}
		}

		private const string PLAY_OPEN_STATE_NAME = "Open";

		private const string PLAY_CLOSE_STATE_NAME = "Close";

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsToggleButton consecutiveToggle;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsToggleButton autoToggle;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsToggleButton fastToggle;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton skipButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton logButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton hideUIButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton closeButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.Scenario.ScenarioBookMarkButton bookMarkButton;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Animator animator;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.CanvasGroup canvasGroup;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform rectTransform;

		public ViewData Data { get; private set; }

		public bool IsOpen
		{
			get
			{
				if (canvasGroup.isActiveAndEnabled)
				{
					return rectTransform.rect.height > 0f;
				}
				return false;
			}
		}

		public void Setup(ViewData viewData)
		{
			Data = viewData;
			SetCallback();
			SetView();
		}

		private void SetCallback()
		{
			skipButton.RemoveAllAndAddListener(OnClickSkip);
			logButton?.RemoveAllAndAddListener(OnClickLog);
			hideUIButton?.RemoveAllAndAddListener(OnClickVisible);
			bookMarkButton?.SetCallback(OnClickBookMark);
			closeButton.RemoveAllAndAddListener(() =>
			{
				Data.OnClose?.Invoke();
			});
		}

		private void SetView()
		{
			bool isAutoMode = Data.PlayerData.IsAutoMode;
			autoToggle.Setup(onToggleChanged: (bool _) =>
			{
				OnClickAuto();
			}, state: (!isAutoMode) ? UIPartsToggleBase.State.Off : UIPartsToggleBase.State.On);
			if (fastToggle != null)
			{
				bool isSkipMode = Data.PlayerData.IsSkipMode;
				fastToggle.Setup(onToggleChanged: (bool _) =>
				{
					OnClickFastForward();
				}, state: (!isSkipMode) ? UIPartsToggleBase.State.Off : UIPartsToggleBase.State.On);
			}
			SetConsecutiveToggle();
			SetupBookMarkButton();
		}

		private void SetConsecutiveToggle()
		{
			if (consecutiveToggle == null)
			{
				return;
			}
			global::Sekai.Scenario.ScenarioPlayerData playerData = Data.PlayerData;
			if (playerData.EnabledConsecutiveScenarioPlay)
			{
				bool isConsecutiveScenarioPlay = playerData.IsConsecutiveScenarioPlay;
				consecutiveToggle.Setup(onToggleChanged: (bool _) =>
				{
					OnClickConsecutivePlay();
				}, state: (!isConsecutiveScenarioPlay) ? UIPartsToggleBase.State.Off : UIPartsToggleBase.State.On);
			}
			else
			{
				consecutiveToggle.Setup();
			}
		}

		private void SetupBookMarkButton()
		{
			global::Sekai.Scenario.ScenarioBookMarkButton scenarioBookMarkButton = bookMarkButton;
			if (scenarioBookMarkButton is not null)
			{
				global::Sekai.Scenario.ScenarioPlayerData playerData = Data.PlayerData;
				scenarioBookMarkButton.Setup(playerData.EnabledBookMark, playerData.CanBookMark, playerData.IsSettingBookMark);
			}
		}

		public void Refresh(global::Sekai.Scenario.ScenarioPlayerData playerData)
		{
			Data.PlayerData = playerData;
			SetView();
		}

		public void Open(bool immediately = false)
		{
			if (immediately)
			{
				animator.PlaySkip("Open");
				return;
			}
			canvasGroup.interactable = false;
			animator.Play("Open");
			StartCoroutine(WaitAnimation(() =>
			{
				canvasGroup.interactable = true;
			}));
		}

		public void Close(bool immediately = false)
		{
			if (immediately)
			{
				animator.Skip("Close");
				return;
			}
			canvasGroup.interactable = false;
			animator.Play("Close");
			StartCoroutine(WaitAnimation(() =>
			{
				canvasGroup.interactable = true;
			}));
		}

		public void CloseWithoutAnimation()
		{
			animator.Skip("Close");
		}

		private global::System.Collections.IEnumerator WaitAnimation(global::System.Action onEndAnimation)
		{
			yield return null;
			yield return new global::UnityEngine.WaitUntil(() => animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f);
			onEndAnimation?.Invoke();
		}

		private void OnClickSkip()
		{
			Data.OnClickAllSkip?.Invoke();
		}

		private void OnClickAuto()
		{
			Data.OnChangeAutoMode?.Invoke();
		}

		private void OnClickFastForward()
		{
			Data.OnChangeSkipMode?.Invoke();
		}

		private void OnClickLog()
		{
			Data.OnClickShowLog?.Invoke();
		}

		private void OnClickVisible()
		{
			Data.OnChangeHideUI?.Invoke();
		}

		private void OnClickConsecutivePlay()
		{
			Data.OnClickConsecutivePlay?.Invoke();
		}

		private void OnClickBookMark()
		{
			Data.OnClickBookMark?.Invoke();
		}

		private void SetInteractive(bool interactive)
		{
			canvasGroup.interactable = interactive;
		}
	}
}
