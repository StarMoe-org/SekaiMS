using System;
using CP;
using DG.Tweening;
using JetBrains.Annotations;
using Sekai.Mysekai.ActionButton;


using Sekai.UI;
using UnityEngine;
using UnityEngine.Serialization;

namespace Sekai.Mysekai
{
	public class ScreenLayerMysekaiMyRoomView : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		internal MysekaiMenuUIContent _menuUIContent;

		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.ActionButton.MysekaiActionButtonsView _actionButtonsView;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _UnderButtonRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _closePosition;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform _openPosition;

		[global::UnityEngine.SerializeField]
		internal MysekaiCustomButton _editModeButton;

		[global::UnityEngine.SerializeField]
		private MysekaiCustomButton _endBirthdayPartyButton;

		[global::UnityEngine.Serialization.FormerlySerializedAsAttribute("_selectFixtureHeadUpDisplay")]
		[global::UnityEngine.SerializeField]
		private SelectFixtureHeadUpDisplayView selectFixtureHeadUpDisplayView;

		

		private bool _isHideUI;

		public global::Sekai.Mysekai.ActionButton.MysekaiActionButtonsView ActionButtonsView => _actionButtonsView;

		public SelectFixtureHeadUpDisplayView SelectFixtureHeadUpDisplayView => selectFixtureHeadUpDisplayView;

		public global::Sekai.UI.CustomButton EditModeButton => _editModeButton.Button;

		public MysekaiMissionHomePanel MissionPanel => _menuUIContent.MissionPanel;

		public void Setup(ScreenLayerMysekaiMyRoomModel model, global::System.Action changeSite, global::System.Action onClickEditMode, global::System.Action onShowEntryDetail, global::System.Action onChangeReviewStatus)
		{
			SetupCommonUIContent(model, changeSite);
			SetUpEditModeButton(model.IsAllowedToEdit(), onClickEditMode);
			ShowUI(model.IsOwner);
			OpenUnderButtonRoot();
			HideHousingCompetitionHeaderMenu();
		}

		

		// SekaiMS: the housing competition is cut, so there is never an entry, and SetupMysekaiHousingCompetitionHeaderMenuView
		// hid its header (HeaderMenuView.Hide = SetActive(false)); the header's script is gone, so hide the object by name.
		private void HideHousingCompetitionHeaderMenu()
		{
			foreach (global::UnityEngine.Transform child in GetComponentsInChildren<global::UnityEngine.Transform>(includeInactive: true))
			{
				if (child.name == "MysekaiHousingCompetitionHeaderMenuView")
				{
					child.gameObject.SetActive(value: false);
				}
			}
		}

		public void SetUpEditModeButton(bool isActive, global::System.Action onClick)
		{
			_editModeButton.SetActive(isActive);
			_editModeButton.RemoveAllAndAddListener(onClick);
			if (MysekaiTutorialManager.IsTutorial)
			{
				VisibleEditButton(MysekaiMenuUIContent.TutorialEnableEdit);
			}
		}

		public void SetupCommonUIContent(ScreenLayerMysekaiMyRoomModel model, global::System.Action onClickChangeSite)
		{
			MysekaiMenuUIContent.ContentData contentData = CreateMenuContentData(model, onClickChangeSite);
			_menuUIContent.Setup(contentData);
		}

		private MysekaiMenuUIContent.ContentData CreateMenuContentData(ScreenLayerMysekaiMyRoomModel model, global::System.Action onClickChangeSite)
		{
			
			ScreenLayerMysekaiMyRoomModel screenLayerMysekaiMyRoomModel = model;
			return new MysekaiMenuUIContent.ContentData(onClickChangeSite, showsSiteMapButton: false, screenLayerMysekaiMyRoomModel.IsOwner, screenLayerMysekaiMyRoomModel.UserName, () =>
			{
				ScreenLayerMysekaiMyRoomModel screenLayerMysekaiMyRoomModel2 = model;
				ShowUI(screenLayerMysekaiMyRoomModel2.IsOwner);
			}, HideUI);
		}

		public void Initialize()
		{
		}

		public void ReviewStatusChanged()
		{
			
		}

		private void Update()
		{
			selectFixtureHeadUpDisplayView.UpdateFollowTargetPos();
		}

		public void ShowUI(bool isOwner)
		{
			if (MysekaiTutorialManager.IsTutorial)
			{
				VisibleEditButton(MysekaiMenuUIContent.TutorialEnableEdit);
				_endBirthdayPartyButton.SetActive(isActive: false);
			}
			else if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.HasContext(MysekaiContextType.Birthday))
			{
				SetUIForBirthday();
			}
			else {
				SetUIForNormal(isOwner);
			}
		}

		private void SetUIForNormal(bool isOwner)
		{
			_menuUIContent.VisibleMissionPanel(isVisible: true);
			_menuUIContent.RefreshMissionContent();
			_endBirthdayPartyButton.SetActive(isActive: false);
			_menuUIContent.HideBackButton();
			_menuUIContent.EnableMenuButton(isEnable: true);
			_menuUIContent.HideWorldMapButton();
			VisibleEditButton(isOwner);
		}

		public void SetUIForMysekaiHousingCompetition()
		{
			_menuUIContent.VisibleMissionPanel(isVisible: true);
			_menuUIContent.RefreshMissionContent();
			_endBirthdayPartyButton.SetActive(isActive: false);
			_menuUIContent.HideBackButton();
			_menuUIContent.EnableMenuButton(isEnable: true);
			VisibleEditButton(isVisible: false);
			_menuUIContent.HideWorldMapButton();
		}

		private void SetUIForBirthday()
		{
			MysekaiBirthdayPartyContext context = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.GetContext<MysekaiBirthdayPartyContext>();
			if (context != null)
			{
				if (context.BirthdayContextType == MysekaiBirthdayPartyContextType.AfterClose)
				{
					_menuUIContent.VisibleMissionPanel(isVisible: true);
					_menuUIContent.RefreshMissionContent();
					VisibleEditButton(isVisible: false);
					_endBirthdayPartyButton.SetActive(isActive: false);
					_menuUIContent.HideWorldMapButton();
					_menuUIContent.EnableMenuButton(isEnable: false);
				}
				else
				{
					VisibleEditButton(isVisible: false);
					VisibleEndBirthdayPartyButton(isVisible: true);
					_menuUIContent.HideWorldMapButton();
				}
				_menuUIContent.VisibleMissionPanel(isVisible: false);
			}
		}

		public void HideUI()
		{
			VisibleEditButton(isVisible: false);
			_endBirthdayPartyButton.SetActive(isActive: false);
		}

		public void OpenUnderButtonRoot()
		{
			global::DG.Tweening.ShortcutExtensions.DOMove(_UnderButtonRoot, _openPosition.position, 0.25f).SetEase(global::DG.Tweening.Ease.OutBack);
		}

		public void CloseUnderButtonRoot()
		{
			global::DG.Tweening.ShortcutExtensions.DOMove(_UnderButtonRoot, _closePosition.position, 0.25f).SetEase(global::DG.Tweening.Ease.OutBack);
		}

		public void VisibleEditButton(bool isVisible)
		{
			_editModeButton.gameObject.SetActive(isVisible);
		}

		public void VisibleEndBirthdayPartyButton(bool isVisible)
		{
			_endBirthdayPartyButton.SetActive(isVisible);
			if (isVisible)
			{
				_endBirthdayPartyButton.enabled = true;
			}
		}

		private void OnReceiveTutorialSetupHomeButton(MysekaiEventDataBase eventDataBase)
		{
			if (eventDataBase != null && eventDataBase is TutorialSetupHomeButtonEventData)
			{
				TutorialSetupHomeButtonEventData tutorialSetupHomeButtonEventData = eventDataBase as TutorialSetupHomeButtonEventData;
				if (tutorialSetupHomeButtonEventData.IsOverwrite)
				{
					MysekaiMenuUIContent.CacheHomeButtonEvent(tutorialSetupHomeButtonEventData);
				}
				VisibleEditButton(MysekaiMenuUIContent.TutorialEnableEdit);
			}
		}

		private void OnEnable()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.TutorialSetupHomeButton, OnReceiveTutorialSetupHomeButton);
		}

		private void OnDisable()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.TutorialSetupHomeButton, OnReceiveTutorialSetupHomeButton);
		}

		public void SetOnClickBackButton(global::System.Action onClickBackButton)
		{
			_menuUIContent.SetOnClickBackButton(onClickBackButton);
		}

		public void SetOnClickEndBirthdayPartyButton(global::System.Action action)
		{
			_endBirthdayPartyButton.RemoveAllAndAddListener(action);
		}
	}
}
