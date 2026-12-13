using System;
using System.Linq;
using CP;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Sekai.ApiData;
using Sekai.Mysekai.ContentList;
using Sekai.Mysekai.Event;
using Sekai.Mysekai.Multi;
using Sekai.Mysekai.Site;
using Sekai.Mysekai.SiteEdit;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class ScreenLayerSiteEditMode : global::Sekai.ScreenLayer
	{
		[global::UnityEngine.SerializeField]
		private ExpansionContentListSelector _contentListSelector;

		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.SiteEdit.SiteEditView _siteEditView;

		[global::UnityEngine.SerializeField]
		private FixtureEditHeadUpDisplay _fixtureEditHeadUpDisplay;

		[global::UnityEngine.SerializeField]
		private PlacedCountHeadUpDisplay _placedCountHeadUpDisplay;

		[global::UnityEngine.SerializeField]
		private SequentialFixtureMarker _sequentialFixtureStartMarker;

		[global::UnityEngine.SerializeField]
		private SequentialFixtureMarker _sequentialFixtureEndMarker;

		[global::UnityEngine.SerializeField]
		private EditTargetIcon _groundEditTargetIcon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.ContentList.SiteEditFixtureLayoutCountInfo _fixtureLayoutCountInfo;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _siteEnvironmentSelectContent;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _siteEnvironmentText;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _rightBottomRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _rectangle;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsToggle _showFixtureToggle;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsToggle _switchEditModeToggle;

		[global::UnityEngine.SerializeField]
		private LongTouchGauge _longTouchGauge;

		private MysekaiFixtureFilteredData _fixtureFilteredData;

		private SiteLayoutEditor _siteLayoutEditor;

		private int _currentSelectedCellIndex;

		private global::DG.Tweening.Tweener _scaleRectangleAnimation;

		private bool _isPlacingFixture;

		public global::Sekai.UI.CustomButton DecideButton => _fixtureEditHeadUpDisplay.DecideButton;

		public global::Sekai.UI.CustomButton SaveButton => _siteEditView.SaveButton;

		public void SetSiteLayoutEditor(SiteLayoutEditor siteLayoutEditor)
		{
			_siteLayoutEditor = siteLayoutEditor;
		}

		protected override void OnBoot(global::Sekai.ScreenLayer.BootArgBase bootArgBase)
		{
			_fixtureFilteredData = MysekaiFixtureFilteredData.LoadFromStorage(MysekaiFixtureFilteredData.SearchTargetType.SiteEdit);
			_longTouchGauge.Setup();
			_longTouchGauge.Hide();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.FixtureFilterSettingChanged, OnChangedFixtureFilterSetting);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.UpdateEditActionSelector, OnReceiveEditActionSelectorEventData);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.ChangeSiteEditState, OnReceiveChangeSiteEditStateEvent);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.ChangeSiteEnvironment, OnReceiveChangeSiteEnvironmentEvent);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.UpdateSequentialFixtureMarker, OnReceiveUpdateSequentialFixtureMarker);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.UpdateFixtureCount, OnUpdateFixtureCount);
			ScreenBootDone();
		}

		protected override void OnInitComponent()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.ChangeState(PlayerActionState.Edit);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.ChangeState(GameStateType.Edit);
			if (!MysekaiTutorialManager.IsTutorial && global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayPlayerController>.ExistsInstance)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayPlayerController>.Instance.HidePlayerInfo();
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendPlayerStatusIconType(global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.Edit);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.ShowTransparentBlock(global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType);
			SetupFixtureSelector();
			SetupMissionTargetForUpperTab();
			SetupHeadUpDisplay();
			SwitchViewEditMode();
			SwitchListInnerBottomInfo();
			SetupShowFixtureToggle();
			SetupSwitchGroundEditModeToggle();
			RefreshLayoutedCountView();
			int fixedHomesitePhenomenaId = SiteEnvironmentUtility.GetFixedHomesitePhenomenaId();
			int? num = null;
			UpdateSiteEnvironmentInfo(fixedHomesitePhenomenaId);
			InitializeSelectContent();
			bool flag = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayPlayerController>.Instance.ShowDisableSiteEditModeDialogIfNeeded(() =>
			{
				global::Sekai.ScreenManager.Instance.BackUIScreen();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.ChangeState(PlayerActionState.Idle);
			});
			TutorialNavigationSetup(isVisible: false);
		}

		private void TutorialNavigationSetup(bool isVisible)
		{
			if (MysekaiTutorialManager.IsTutorial)
			{
				ScreenLayerMysekaiHUD layerComponent = global::Sekai.ScreenManager.Instance.GetLayerComponent<ScreenLayerMysekaiHUD>(global::Sekai.MenuScreenType.MysekaiHUD);
				if (!(layerComponent == null))
				{
					layerComponent.VisibleTutorialNavigation(isVisible);
				}
			}
		}

		private void SetupFixtureSelector()
		{
			_contentListSelector.Setup(GetContentListType(), OnReceiveFixtureSelectorEvent, isCalcColumnCount: true, null, InitializeSelectContent);
			_contentListSelector.SetOnSearch(OnSearch);
			_contentListSelector.SetTabClickSe("se_mysekai_ui_select");
			_contentListSelector.OnSelectContentType = OnSelectContentType;
			_contentListSelector.OnSelectGenreAction = OnSelectGenre;
			_siteEditView.Setup(OnRemoveFixtureAll, OnMoveToPreset, OnReceiveSaveLayout);
		}

		private void SetupHeadUpDisplay()
		{
			_fixtureEditHeadUpDisplay.Initialize(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera, OnRemoveFixture, OnClickDecideButton, OnClickCancelButton);
			_placedCountHeadUpDisplay.Initialize();
			_sequentialFixtureStartMarker.Initialize();
			_sequentialFixtureEndMarker.Initialize();
		}

		private void SetupShowFixtureToggle()
		{
			global::Sekai.UIPartsToggle showFixtureToggle = _showFixtureToggle;
			if (MysekaiTutorialManager.IsTutorial)
			{
				showFixtureToggle.ToggleDisable();
				return;
			}
			showFixtureToggle.ToggleOn();
			_showFixtureToggle.OnToggleOn = () =>
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.SwitchFixtureActiveStatus, new SwitchFixtureActiveStatusEventData(isActive: true));
			};
			_showFixtureToggle.OnToggleOff = () =>
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.SwitchFixtureActiveStatus, new SwitchFixtureActiveStatusEventData(isActive: false));
			};
		}

		private void SetupSwitchGroundEditModeToggle()
		{
			global::Sekai.UIPartsToggle switchEditModeToggle = _switchEditModeToggle;
			if (MysekaiTutorialManager.IsTutorial)
			{
				switchEditModeToggle.ToggleDisable();
				return;
			}
			switchEditModeToggle.ToggleOff();
			_switchEditModeToggle.OnToggleOn = OnSwitchEditModeToggleOn;
			_switchEditModeToggle.OnToggleOff = OnSwitchEditModeToggleOff;
		}

		private void SetupMissionTargetForUpperTab()
		{
			int currentSiteId = global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSiteId();
			ExpansionContentListSelector contentListSelector = _contentListSelector;
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				global::Sekai.Mysekai.ContentList.ContentListType[] tabGroupTypes = contentListSelector.TabGroupTypes;
				if (num >= tabGroupTypes.Length)
				{
					break;
				}
				global::Sekai.Mysekai.ContentList.ContentListType contentListType = tabGroupTypes[(nint)num];
				if ((uint)contentListType <= 4u)
				{
					bool isMission;
					switch (contentListType)
					{
					case global::Sekai.Mysekai.ContentList.ContentListType.Wall:
						isMission = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MysekaiMissionRequireData.IsPutWall(currentSiteId);
						break;
					case global::Sekai.Mysekai.ContentList.ContentListType.Road:
						isMission = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MysekaiMissionRequireData.IsPutGround(currentSiteId);
						break;
					default:
						isMission = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MysekaiMissionRequireData.IsPutFloor(currentSiteId);
						break;
					case global::Sekai.Mysekai.ContentList.ContentListType.Fence:
						goto IL_0184;
					}
					contentListSelector.SetMissionTarget(num2, isMission);
				}
				IL_0184:
				contentListSelector = _contentListSelector;
				num++;
				num2++;
			}
		}

		private void OnUpdateFixtureCount(MysekaiEventDataBase data)
		{
			SetupMissionTargetForUpperTab();
		}

		private void OnReceiveFixtureSelectorEvent(global::Sekai.Mysekai.ContentList.ContentListBase contentListBase, object obj, int selectIndex)
		{
			if (contentListBase != _contentListSelector.SelectList || global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayPlayerController>.Instance.ShowDisableSiteEditModeDialogIfNeeded(() =>
			{
				global::Sekai.ScreenManager.Instance.BackUIScreen();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.ChangeState(PlayerActionState.Idle);
			}) || obj == null)
			{
				return;
			}
			if (obj is UIPartsFixtureThumbnail.FixtureThumbnailData)
			{
				UIPartsFixtureThumbnail.FixtureThumbnailData fixtureThumbnailData = obj as UIPartsFixtureThumbnail.FixtureThumbnailData;
				global::Sekai.ApiData.MasterMysekaiFixture masterFixture = fixtureThumbnailData.MasterFixture;
				global::Sekai.MysekaiFixtureType fixtureType = masterFixture.FixtureType;
				if ((uint)(fixtureType + -4) >= 2u)
				{
					if (fixtureType == global::Sekai.MysekaiFixtureType.system)
					{
						if (MysekaiFixtureUtility.IsHomeFixture(masterFixture.id))
						{
							if (CheckReplaceFixture(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetHomeFixture().FixtureId, fixtureThumbnailData.MasterFixture.id))
							{
								return;
							}
							goto IL_026f;
						}
						masterFixture = fixtureThumbnailData.MasterFixture;
					}
					if (CheckPutLimit(masterFixture.id, fixtureThumbnailData.TextureId))
					{
						return;
					}
				}
				IL_026f:
				SelectFixtureProcessAsync(new FixtureSelectorEventData(fixtureThumbnailData)).Forget();
				SetupGroundEditTargetIcon(fixtureThumbnailData);
			}
			if (obj is CustomFixtureOrnamentData)
			{
				OpenMysekaiCustomFixtureEditor(obj as CustomFixtureOrnamentData);
			}
		}

		private bool CheckPutLimit(int fixtureId, int colorId)
		{
			bool flag = SiteEditModeUtility.CanPutFixtureInCurrentSite(fixtureId, colorId);
			if (!flag)
			{
				global::Sekai.SubWindowDialog subWindowDialog = global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<global::Sekai.SubWindowDialog>(global::Sekai.WordingManager.Get("MSG_MYSEKAI_FIXTURE_PUT_COST_LIMIT_OVER"));
			}
			return !flag;
		}

		private bool CheckReplaceFixture(int prevFixtureId, int nextFixtureId)
		{
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(prevFixtureId);
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture2 = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(nextFixtureId);
			if (masterFixture == null)
			{
				return false;
			}
			if (masterFixture2 == null)
			{
				return false;
			}
			if (SiteEditModeUtility.CanReplaceFixture(masterFixture2.firstPutCost, masterFixture.firstPutCost))
			{
				return false;
			}
			global::Sekai.SubWindowDialog subWindowDialog = global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<global::Sekai.SubWindowDialog>(global::Sekai.WordingManager.Get("MSG_MYSEKAI_FIXTURE_PUT_COST_LIMIT_OVER"));
			return true;
		}

		private void OnClickFixtureSelectCell(FixtureSelectorEventData eventData)
		{
			SelectFixtureProcessAsync(eventData).Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask SelectFixtureProcessAsync(FixtureSelectorEventData eventData)
		{
			if (_isPlacingFixture)
			{
				return;
			}
			try
			{
				global::Sekai.ScreenManager.Instance.DisableTapScreen(this);
				SiteLayoutEditor siteLayoutEditor = _siteLayoutEditor;
				_isPlacingFixture = true;
				if (siteLayoutEditor != null)
				{
					await siteLayoutEditor.OnClickFixtureSelectCell(eventData, this.GetCancellationTokenOnDestroy());
				}
				RefreshLayoutedCountView();
			}
			catch (global::System.Exception ex)
			{
				if (((!(ex is global::System.OperationCanceledException)) ? 10 : 9) != 9)
				{
					global::CP.LogUtility.LogException(ex);
				}
			}
			finally
			{
				_isPlacingFixture = false;
				global::Sekai.ScreenManager.Instance.EnableTapScreen(this);
			}
		}

		private void OnReceiveEditActionSelectorEventData(MysekaiEventDataBase eventDataBase)
		{
			if (eventDataBase != null && eventDataBase is UpdateEditActionSelectorEventData)
			{
				UpdateEditActionSelectorEventData.ContentListSetType contentListSetTypeValue = (eventDataBase as UpdateEditActionSelectorEventData).ContentListSetTypeValue;
				if ((uint)contentListSetTypeValue > 3u)
				{
					throw new global::System.ArgumentOutOfRangeException();
				}
				switch (contentListSetTypeValue)
				{
				case UpdateEditActionSelectorEventData.ContentListSetType.None:
					break;
				case UpdateEditActionSelectorEventData.ContentListSetType.ShowMax:
					_contentListSelector.ShowMaxSelector();
					break;
				case UpdateEditActionSelectorEventData.ContentListSetType.Show:
					_contentListSelector.ShowSelector();
					break;
				case UpdateEditActionSelectorEventData.ContentListSetType.Hide:
					_contentListSelector.HideSelector();
					break;
				}
			}
		}

		private void OnReceiveChangeSiteEditStateEvent(MysekaiEventDataBase eventDataBase)
		{
			if (eventDataBase == null || !(eventDataBase is ChangeSiteEditStateEventData))
			{
				return;
			}
			ChangeSiteEditStateEventData changeSiteEditStateEventData = eventDataBase as ChangeSiteEditStateEventData;
			_siteEditView.SetEnableChangeLookButton((uint)changeSiteEditStateEventData.NextTabType < 4u);
			switch (changeSiteEditStateEventData.NextTabType)
			{
			case global::Sekai.Mysekai.ContentList.ContentListType.Fence:
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiFenceDrawManager>.Instance.Show();
				break;
			case global::Sekai.Mysekai.ContentList.ContentListType.Road:
				if (_showFixtureToggle.ToggleState == global::Sekai.UIPartsToggleBase.State.Off)
				{
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiFenceDrawManager>.Instance.Hide();
				}
				break;
			}
		}

		private void OnRemoveFixture()
		{
			if (!global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayPlayerController>.Instance.ShowDisableSiteEditModeDialogIfNeeded(() =>
			{
				global::Sekai.ScreenManager.Instance.BackUIScreen();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.ChangeState(PlayerActionState.Idle);
			}))
			{
				_siteLayoutEditor?.RemoveFixture();
				RefreshLayoutedCountView();
			}
		}

		private void OnClickDecideButton()
		{
			if (!global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayPlayerController>.Instance.ShowDisableSiteEditModeDialogIfNeeded(() =>
			{
				global::Sekai.ScreenManager.Instance.BackUIScreen();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.ChangeState(PlayerActionState.Idle);
			}))
			{
				_siteLayoutEditor?.OnClickDecideButton();
				RefreshLayoutedCountView();
			}
		}

		private void OnClickCancelButton()
		{
			_siteLayoutEditor?.OnClickCancelButton();
			RefreshLayoutedCountView();
		}

		private void OnRemoveFixtureAll()
		{
			if (!global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayPlayerController>.Instance.ShowDisableSiteEditModeDialogIfNeeded(() =>
			{
				global::Sekai.ScreenManager.Instance.BackUIScreen();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.ChangeState(PlayerActionState.Idle);
			}))
			{
				global::Sekai.Common2ButtonDialog common2ButtonDialog = global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.Common2ButtonDialog>(global::Sekai.DialogType.Common2ButtonDialog, "MSG_MYSEKAI_SITE_LAYOUT_EDIT_CLEAN_UP_CONFIRM", "WORD_CLEAN_UP", "WORD_CANCEL", CleanUpFixture, null);
			}
		}

		private void OnMoveToPreset()
		{
			if (!global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.MysekaiMultiplayPlayerController>.Instance.ShowDisableSiteEditModeDialogIfNeeded(() =>
			{
				global::Sekai.ScreenManager.Instance.BackUIScreen();
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.ChangeState(PlayerActionState.Idle);
			}, verifyAllPlayerPlaces: true))
			{
				MoveToPresetWithValidation();
			}
		}

		private void MoveToPresetWithValidation(bool shouldValidateCutsceneArea = true)
		{
			switch (_siteLayoutEditor.CheckSaveLayout(shouldValidateCutsceneArea))
			{
			case MysekaiLayoutStatus.Success:
			{
				global::Sekai.Common2ButtonDialog common2ButtonDialog = global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.Common2ButtonDialog>(global::Sekai.DialogType.Common2ButtonDialog, "MSG_MYSEKAI_MOVE_TO_PRESET_CONFIRM", "WORD_OK", "WORD_CANCEL", () =>
				{
					MoveToPresetProcessAsync().Forget();
				}, null);
				break;
			}
			default:
				_siteLayoutEditor.ShowErrorGoToHomeDialog();
				break;
			case MysekaiLayoutStatus.CutsceneAreaOverridden:
				_siteLayoutEditor.ShowCutsceneAreaConfirmDialog(() =>
				{
					MoveToPresetWithValidation(shouldValidateCutsceneArea: false);
				}, null);
				break;
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask MoveToPresetProcessAsync()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.LayoutEdit, new LayoutEditEventData(EditActionType.Save));
			RequestSaveLayoutEventData eventData = new RequestSaveLayoutEventData(isNextBackScreen: false);
			if (await _siteLayoutEditor.SaveLayoutAsync(eventData))
			{
				global::Sekai.ScreenManager.Instance.CloseDialogs();
				global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.MysekaiPreset);
			}
		}

		private void OnReceiveSaveLayout()
		{
			if (_showFixtureToggle.ToggleState != global::Sekai.UIPartsToggleBase.State.On)
			{
				_siteLayoutEditor.ShowAllFixture();
			}
			_siteLayoutEditor.SaveLayoutWithValidation();
		}

		private void CleanUpFixture()
		{
			_siteLayoutEditor?.CleanUpLayout();
			RefreshLayoutedCountView();
			_contentListSelector.UpdateCellDataListAll();
		}

		private void RefreshLayoutedCountView()
		{
			ExpansionContentListSelector contentListSelector = _contentListSelector;
			_fixtureLayoutCountInfo.Refresh(contentListSelector.ContentListType);
		}

		public void RefreshWithPlanning(global::Sekai.Mysekai.ContentList.ContentListType contentListType, int fixtureId, int colorId, int planningCount)
		{
			_fixtureLayoutCountInfo.RefreshWithPlanning(contentListType, fixtureId, colorId, planningCount);
		}

		public void UpdatePlanningQuantity(int quantity)
		{
			_groundEditTargetIcon.UpdatePlanningQuantity(quantity);
		}

		private void OnReceiveChangeSiteEnvironmentEvent(MysekaiEventDataBase database)
		{
			if (database != null && database is global::Sekai.Mysekai.Event.ChangeSiteEnvironmentEventData)
			{
				UpdateSiteEnvironmentInfo((database as global::Sekai.Mysekai.Event.ChangeSiteEnvironmentEventData).PhenomenaId);
			}
		}

		private void UpdateSiteEnvironmentInfo(int? phenomenaId)
		{
			if (phenomenaId.HasValue && (long)(uint)phenomenaId.GetValueOrDefault() != 0L)
			{
				global::Sekai.ApiData.MasterMysekaiPhenomena mysekaiPhenomena = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiPhenomena(((int?)phenomenaId).Value);
				if (mysekaiPhenomena != null)
				{
					_siteEnvironmentText.text = mysekaiPhenomena.name;
				}
			}
			else
			{
				_siteEnvironmentText.text = global::Sekai.WordingManager.Get("WORD_PHENOMENA_DEFAULT");
			}
		}

		private void OnSearch()
		{
			MysekaiFixtureTagUtility.ShowMysekaiFixtureSearchDialog(ApplyFixtureFilter, isShowNotCreatedFilter: false, MysekaiFixtureFilteredData.SearchTargetType.SiteEdit);
		}

		private void ApplyFixtureFilter()
		{
			_fixtureFilteredData = MysekaiFixtureFilteredData.LoadFromStorage(MysekaiFixtureFilteredData.SearchTargetType.SiteEdit);
			_contentListSelector.SelectList.UpdateView();
			_contentListSelector.SelectList.UpdateCellDataList();
		}

		private void OnChangedFixtureFilterSetting(MysekaiEventDataBase eventDataBase)
		{
			if (eventDataBase != null && eventDataBase is FixtureFilterSettingChangedEventData)
			{
				FixtureFilterSettingChangedEventData fixtureFilterSettingChangedEventData = eventDataBase as FixtureFilterSettingChangedEventData;
				ApplyFixtureFilter();
			}
		}

		private void SetupGroundEditTargetIcon(UIPartsFixtureThumbnail.FixtureThumbnailData thumbnailData)
		{
			bool flag = ShouldShowGroundEditTargetIcon(thumbnailData);
			EditTargetIcon groundEditTargetIcon = _groundEditTargetIcon;
			if (flag)
			{
				groundEditTargetIcon.Show();
				_groundEditTargetIcon.ChangeTargetIcon(thumbnailData);
				_contentListSelector.SelectList.OnExcuteAllCell((global::Sekai.UI.ListViewItem item, int i) =>
				{
					if (item is not null)
					{
						if (!(item is global::Sekai.UI.FixtureSelectCell))
						{
							throw new global::System.InvalidCastException();
						}
						global::Sekai.UI.FixtureSelectCell fixtureSelectCell = item as global::Sekai.UI.FixtureSelectCell;
						UIPartsFixtureThumbnail.FixtureThumbnailData fixtureThumbnailData = thumbnailData;
						fixtureSelectCell.SetSelected(fixtureThumbnailData.MasterFixture.id, fixtureThumbnailData.TextureId);
					}
				});
			}
			else
			{
				groundEditTargetIcon.Hide();
			}
		}

		private bool ShouldShowGroundEditTargetIcon(UIPartsFixtureThumbnail.FixtureThumbnailData thumbnailData)
		{
			if (thumbnailData != null)
			{
				if (_contentListSelector.ContentListType == global::Sekai.Mysekai.ContentList.ContentListType.Fence)
				{
					return true;
				}
				return _contentListSelector.ContentListType == global::Sekai.Mysekai.ContentList.ContentListType.Road;
			}
			return false;
		}

		private bool ShouldShowToggle()
		{
			if (_contentListSelector.ContentListType == global::Sekai.Mysekai.ContentList.ContentListType.Fence)
			{
				return true;
			}
			return _contentListSelector.ContentListType == global::Sekai.Mysekai.ContentList.ContentListType.Road;
		}

		private void InitializeSelectContent()
		{
			try
			{
				if (_contentListSelector.SelectList == null)
				{
					return;
				}
				var (targetId, textureId) = GetSelectedCellData();
				_contentListSelector.SelectList.OnExcuteAllCell((global::Sekai.UI.ListViewItem cell, int i) =>
				{
					if (cell is not null)
					{
						if (cell is global::Sekai.UI.FixtureSelectCell)
						{
							(cell as global::Sekai.UI.FixtureSelectCell).SetSelected(targetId, textureId);
						}
						if (cell is global::Sekai.UI.SiteEnvironmentSelectCell && cell is global::Sekai.UI.SiteEnvironmentSelectCell siteEnvironmentSelectCell)
						{
							siteEnvironmentSelectCell.SetSelected(_siteLayoutEditor.PhenomenaId.GetValueOrDefault());
						}
					}
				});
			}
			catch (global::System.Exception exception)
			{
				global::CP.LogUtility.LogException(exception);
			}
		}

		private (int targetId, int textureId) GetSelectedCellData()
		{
			global::Sekai.Mysekai.ContentList.ContentListType selectTagGroupType = _contentListSelector.SelectTagGroupType;
			int num;
			int item;
			if ((uint)selectTagGroupType <= 4u)
			{
				global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData mysekaiFixtureSurfaceAppearanceData;
				int textureId;
				int? num3;
				switch (selectTagGroupType)
				{
				case global::Sekai.Mysekai.ContentList.ContentListType.Wall:
				{
					ISiteController currentSite3 = global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSite();
					if (currentSite3 != null)
					{
						MysekaiSiteModel siteModel3 = currentSite3.SiteModel;
						if (siteModel3 == null)
						{
							num = 0;
						}
						else
						{
							global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData surfaceAppearanceWallData = siteModel3.SurfaceAppearanceWallData;
							if (surfaceAppearanceWallData == null)
							{
								num = 0;
							}
							else
							{
								int mysekaiFixtureId2 = surfaceAppearanceWallData.mysekaiFixtureId;
								int? num4 = null;
								num = new int?(mysekaiFixtureId2).GetValueOrDefault();
							}
						}
					}
					else
					{
						num = 0;
					}
					ISiteController currentSite4 = global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSite();
					if (currentSite4 == null)
					{
						goto IL_04ae;
					}
					MysekaiSiteModel siteModel4 = currentSite4.SiteModel;
					if (siteModel4 == null)
					{
						num = ((currentSite4 != null) ? num : 0);
						item = 0;
						break;
					}
					mysekaiFixtureSurfaceAppearanceData = siteModel4.SurfaceAppearanceWallData;
					if (mysekaiFixtureSurfaceAppearanceData != null)
					{
						num = ((currentSite4 != null) ? num : 0);
						goto IL_043c;
					}
					num = ((currentSite4 != null) ? num : 0);
					item = 0;
					break;
				}
				case global::Sekai.Mysekai.ContentList.ContentListType.Floor:
				{
					ISiteController currentSite = global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSite();
					if (currentSite != null)
					{
						MysekaiSiteModel siteModel = currentSite.SiteModel;
						if (siteModel == null)
						{
							num = 0;
						}
						else
						{
							global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData surfaceAppearanceFloorData = siteModel.SurfaceAppearanceFloorData;
							if (surfaceAppearanceFloorData == null)
							{
								num = 0;
							}
							else
							{
								int mysekaiFixtureId = surfaceAppearanceFloorData.mysekaiFixtureId;
								int? num2 = null;
								num = new int?(mysekaiFixtureId).GetValueOrDefault();
							}
						}
					}
					else
					{
						num = 0;
					}
					ISiteController currentSite2 = global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSite();
					if (currentSite2 == null)
					{
						goto IL_04ae;
					}
					MysekaiSiteModel siteModel2 = currentSite2.SiteModel;
					if (siteModel2 == null)
					{
						num = ((currentSite2 != null) ? num : 0);
						item = 0;
						break;
					}
					mysekaiFixtureSurfaceAppearanceData = siteModel2.SurfaceAppearanceFloorData;
					if (mysekaiFixtureSurfaceAppearanceData != null)
					{
						num = ((currentSite2 != null) ? num : 0);
						goto IL_043c;
					}
					num = ((currentSite2 != null) ? num : 0);
					item = 0;
					break;
				}
				case global::Sekai.Mysekai.ContentList.ContentListType.Road:
				case global::Sekai.Mysekai.ContentList.ContentListType.Fence:
					num = _groundEditTargetIcon.FixtureId;
					item = _groundEditTargetIcon.TextureId;
					break;
				default:
					{
						num = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetHomeFixture()?.FixtureId ?? 0;
						item = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetHomeFixture()?.ColorId ?? 0;
						break;
					}
					IL_04ae:
					item = 0;
					break;
					IL_043c:
					textureId = mysekaiFixtureSurfaceAppearanceData.textureId;
					num3 = null;
					item = new int?(textureId).GetValueOrDefault();
					break;
				}
			}
			else
			{
				num = ((selectTagGroupType == global::Sekai.Mysekai.ContentList.ContentListType.SiteEnvironment) ? _siteLayoutEditor.PhenomenaId.GetValueOrDefault() : 0);
				item = 0;
			}
			(int, int) tuple = default;
			return (targetId: num, textureId: item);
		}

		private global::Sekai.Mysekai.ContentList.ContentListType[] GetContentListType()
		{
			global::Sekai.MysekaiSiteType currentSiteType = global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType;
			global::Sekai.Mysekai.ContentList.ContentListType[] array;
			if ((uint)(currentSiteType + -1) < 3u)
			{
				array = new global::Sekai.Mysekai.ContentList.ContentListType[2];
				int num = array.Length;
				array[0] = global::Sekai.Mysekai.ContentList.ContentListType.Floor;
				if (num == 1)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array[1] = global::Sekai.Mysekai.ContentList.ContentListType.Wall;
			}
			else if (currentSiteType == global::Sekai.MysekaiSiteType.home_site)
			{
				array = new global::Sekai.Mysekai.ContentList.ContentListType[3];
				int num2 = array.Length;
				array[1] = global::Sekai.Mysekai.ContentList.ContentListType.Road;
				if (num2 == 2)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				array[2] = global::Sekai.Mysekai.ContentList.ContentListType.SiteEnvironment;
			}
			else
			{
				global::CP.LogUtility.LogError($"{(global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType)}は呼ばれない想定");
				array = null;
			}
			return array;
		}

		protected override void OnScreenStart()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_change_layout");
		}

		protected override void OnFinishStartAnimation()
		{
		}

		public override void OnWillExit()
		{
			global::Sekai.UIPartsToggle showFixtureToggle = _showFixtureToggle;
			if (showFixtureToggle.ToggleState != global::Sekai.UIPartsToggleBase.State.On)
			{
				showFixtureToggle.ToggleOn();
			}
			ScreenWillExitDone();
			foreach (FixtureController cachedFixture in global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetCachedFixtureList())
			{
				cachedFixture.Dispose();
			}
			if (!global::CP.GameObjectUtility.IsNull(_scaleRectangleAnimation))
			{
				_scaleRectangleAnimation.Kill();
				_scaleRectangleAnimation = null;
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.ClearCachedFixtureData();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.GameStateManager>.Instance.ChangeState(GameStateType.Normal);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.Player.ChangeState(PlayerActionState.Idle);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendPlayerStatusIconType(global::Sekai.Mysekai.Multi.PlayerPropertyConst.PlayerStatusIconType.None);
		}

		protected override void OnExitStart()
		{
		}

		protected override void OnExited()
		{
			_siteLayoutEditor?.Finish();
			MysekaiFixtureFilteredData.SaveToStorage(_fixtureFilteredData, MysekaiFixtureFilteredData.SearchTargetType.SiteEdit);
			if (MysekaiTutorialManager.IsTutorial)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.AvatarDataStore>.Instance.NPCList.ForEach((NPCAvatarPresenter npc) =>
				{
					npc.TutorialResetMoveRest();
				});
			}
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.FixtureFilterSettingChanged, OnChangedFixtureFilterSetting);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.UpdateEditActionSelector, OnReceiveEditActionSelectorEventData);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.LayoutEdit, OnReceiveEditActionSelectorEventData);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.ChangeSiteEnvironment, OnReceiveChangeSiteEnvironmentEvent);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.UpdateSequentialFixtureMarker, OnReceiveUpdateSequentialFixtureMarker);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.UpdateFixtureCount, OnUpdateFixtureCount);
			global::Sekai.ScreenManager.Instance.OnBackUIScreenOverride = null;
			ShowAllFixture();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.HideAllTransparentBlock(global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType);
			_contentListSelector.Dispose();
			_groundEditTargetIcon.Hide();
			TutorialNavigationSetup(isVisible: true);
		}

		protected override void OnExitScene()
		{
		}

		private void OnSelectContentType(int index)
		{
			_contentListSelector.SelectList.OnExcuteAllCell((global::Sekai.UI.ListViewItem cell, int i) =>
			{
				if (cell is not null && cell is global::Sekai.UI.FixtureSelectCell)
				{
					(cell as global::Sekai.UI.FixtureSelectCell).SetSelected(isSelected: false);
				}
			});
			SetupGroundEditTargetIcon(null);
			SwitchViewEditMode();
			SwitchListInnerBottomInfo();
			if (!MysekaiTutorialManager.IsTutorial)
			{
				_showFixtureToggle.ToggleOn();
				_switchEditModeToggle.ToggleOff();
			}
		}

		private void SwitchListInnerBottomInfo()
		{
			RefreshLayoutedCountView();
			global::Sekai.Mysekai.ContentList.ContentListType contentListType = _contentListSelector.ContentListType;
			_siteEnvironmentSelectContent.SetActive(contentListType == global::Sekai.Mysekai.ContentList.ContentListType.SiteEnvironment);
		}

		private void OnSelectGenre(FixtureContentListGenreData genreData)
		{
			foreach (int mainGenreId in genreData.MainGenreIds)
			{
				global::Sekai.ApiData.MasterMysekaiFixtureMainGenre mysekaiFixtureMainGenre = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureMainGenre(mainGenreId);
				if (mysekaiFixtureMainGenre == null)
				{
					continue;
				}
				switch (mysekaiFixtureMainGenre.MainGenreType)
				{
				case global::Sekai.MysekaiFixtureMainGenreType.road:
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.ChangeSiteEditState, new ChangeSiteEditStateEventData(global::Sekai.Mysekai.ContentList.ContentListType.Road));
					SetupGroundEditTargetIcon(null);
					if (!MysekaiTutorialManager.IsTutorial)
					{
						_switchEditModeToggle.ToggleOff();
					}
					break;
				case global::Sekai.MysekaiFixtureMainGenreType.fence:
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.ChangeSiteEditState, new ChangeSiteEditStateEventData(global::Sekai.Mysekai.ContentList.ContentListType.Fence));
					SetupGroundEditTargetIcon(null);
					if (!MysekaiTutorialManager.IsTutorial)
					{
						_switchEditModeToggle.ToggleOff();
					}
					break;
				}
			}
			SwitchViewEditMode();
			InitializeSelectContent();
		}

		public void InitializeMultiSelectArea()
		{
			_rectangle.rectTransform.sizeDelta = global::UnityEngine.Vector2.zero;
		}

		public void DrawMultiSelectArea(GridPosition start, GridPosition end, bool animation)
		{
			GridPosition grid = default;
			grid = new GridPosition((int)((start.X >= end.X) ? end.X : start.X), 0, (int)((start.Z >= end.Z) ? end.Z : start.Z));
			GridPosition grid2 = default;
			grid2 = new GridPosition((int)((start.X <= end.X) ? end.X : start.X), 0, (int)((start.Z <= end.Z) ? end.Z : start.Z));
			global::UnityEngine.Vector3 position = grid.ToFieldPosition().ToVector3();
			global::UnityEngine.Vector3 vector = grid2.ToFieldPosition().ToVector3();
			float tILE_SCALE = MysekaiConstants.TILE_SCALE;
			global::UnityEngine.Camera viewCamera = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ViewCamera;
			global::UnityEngine.Camera uICamera = global::Sekai.ScreenManager.Instance.GetUICamera();
			global::UnityEngine.Vector3 vector2 = viewCamera.WorldToScreenPoint(position);
			global::UnityEngine.Vector3 vector3 = viewCamera.WorldToScreenPoint(new global::UnityEngine.Vector3
			{
				x = vector.x + tILE_SCALE,
				y = vector.y + 0f,
				z = vector.z + tILE_SCALE
			});
			bool flag = global::UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(GetComponent<global::UnityEngine.RectTransform>(), new global::UnityEngine.Vector2
			{
				x = vector2.x,
				y = vector2.y
			}, uICamera, out var localPoint);
			bool flag2 = global::UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(GetComponent<global::UnityEngine.RectTransform>(), new global::UnityEngine.Vector2
			{
				x = vector3.x,
				y = vector3.y
			}, uICamera, out var localPoint2);
			_rectangle.rectTransform.anchoredPosition = new global::UnityEngine.Vector2
			{
				x = (localPoint.x + localPoint2.x) * 0.5f,
				y = (localPoint.y + localPoint2.y) * 0.5f
			};
			if (!global::CP.GameObjectUtility.IsNull(_scaleRectangleAnimation))
			{
				_scaleRectangleAnimation.Kill();
				_scaleRectangleAnimation = null;
			}
			if (animation)
			{
				_scaleRectangleAnimation = global::DG.Tweening.DOTween.To(() => _rectangle.rectTransform.sizeDelta, (global::UnityEngine.Vector2 x) =>
				{
					_rectangle.rectTransform.sizeDelta = x;
				}, new global::UnityEngine.Vector2
				{
					x = global::System.Math.Abs(localPoint2.x - localPoint.x),
					y = global::System.Math.Abs(localPoint2.y - localPoint.y)
				}, 0.25f);
				global::DG.Tweening.Tweener tweener = _scaleRectangleAnimation.Play();
			}
			else
			{
				_rectangle.rectTransform.sizeDelta = new global::UnityEngine.Vector2
				{
					x = global::System.Math.Abs(localPoint2.x - localPoint.x),
					y = global::System.Math.Abs(localPoint2.y - localPoint.y)
				};
			}
		}

		public PlacedCountHeadUpDisplay SetupPlacedCountHeadUpDisplay()
		{
			_placedCountHeadUpDisplay.Show();
			return _placedCountHeadUpDisplay;
		}

		public void SwitchRectangleSprite(bool isShow)
		{
			_rectangle.SetActive(isShow);
		}

		private void OnSwitchEditModeToggleOn()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.ChangeSubEditType, new ChangeSubEditTypeEventData(SubEditType.Select));
			SetupGroundEditTargetIcon(null);
			InitializeSelectContent();
		}

		private void OnSwitchEditModeToggleOff()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.ChangeSubEditType, new ChangeSubEditTypeEventData(SubEditType.Planning));
			SetupGroundEditTargetIcon(null);
			InitializeSelectContent();
		}

		public void ShowLongTouchGauge(global::UnityEngine.Vector2 touchPos)
		{
			_longTouchGauge.Show();
			_longTouchGauge.UpdatePosition(touchPos);
		}

		public void HideLongTouchGauge()
		{
			_longTouchGauge.Hide();
		}

		private void OpenMysekaiCustomFixtureEditor(CustomFixtureOrnamentData customFixtureOrnamentData)
		{
			OpenMysekaiCustomFixtureEditor(new MysekaiCustomFixtureEditorBootData(customFixtureOrnamentData, OnSelectedCustomFixture, CloseCustomFixtureEditor));
		}

		private void OpenMysekaiCustomFixtureEditor(MysekaiCustomFixtureEditorBootData bootData)
		{
			if (!global::Sekai.ScreenManager.Instance.IsActiveScreen(global::Sekai.MenuScreenType.MysekaiCustomFixtureEditor))
			{
				global::Sekai.ScreenManager.Instance.AddScreen(global::Sekai.MenuScreenType.MysekaiCustomFixtureEditor, bootData);
				gameObject.SetActive(value: false);
			}
		}

		private void OnSelectedCustomFixture(FixtureSelectorEventData eventData)
		{
			CloseCustomFixtureEditor();
			if (!CheckPutLimit(eventData.FixtureId, eventData.TextureId))
			{
				SelectFixtureProcessAsync(eventData).Forget();
			}
		}

		private void CloseCustomFixtureEditor()
		{
			if (global::Sekai.ScreenManager.Instance.IsActiveScreen(global::Sekai.MenuScreenType.MysekaiCustomFixtureEditor))
			{
				global::Sekai.ScreenManager.Instance.RemoveScreen(global::Sekai.MenuScreenType.MysekaiCustomFixtureEditor);
			}
			gameObject.SetActive(value: true);
		}

		private void OnReceiveUpdateSequentialFixtureMarker(MysekaiEventDataBase eventDataBase)
		{
			if (eventDataBase == null || !(eventDataBase is UpdateSequentialFixtureMarkerEventData) || !(eventDataBase is UpdateSequentialFixtureMarkerEventData { Type: var type, IsActive: var isActive } updateSequentialFixtureMarkerEventData))
			{
				return;
			}
			if (type != SequentialFixtureMarkerType.Start)
			{
				SequentialFixtureMarker sequentialFixtureEndMarker = _sequentialFixtureEndMarker;
				if (isActive)
				{
					sequentialFixtureEndMarker.Show();
					_sequentialFixtureEndMarker.UpdatePosition(updateSequentialFixtureMarkerEventData.TargetPosition);
				}
				else
				{
					sequentialFixtureEndMarker.Hide();
					_sequentialFixtureEndMarker.UpdatePosition(updateSequentialFixtureMarkerEventData.TargetPosition);
				}
			}
			else
			{
				SequentialFixtureMarker sequentialFixtureStartMarker = _sequentialFixtureStartMarker;
				if (isActive)
				{
					sequentialFixtureStartMarker.Show();
					_sequentialFixtureStartMarker.UpdatePosition(updateSequentialFixtureMarkerEventData.TargetPosition);
				}
				else
				{
					sequentialFixtureStartMarker.Hide();
					_sequentialFixtureStartMarker.UpdatePosition(updateSequentialFixtureMarkerEventData.TargetPosition);
				}
			}
		}

		private void ShowAllFixture()
		{
			foreach (FixtureController item in from fixture in global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetAllFixture()
				where fixture.LocatedSiteType == global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType
				select fixture)
			{
				if (!MysekaiFixtureUtility.IsTransparentBlock(item.FixtureId))
				{
					item.SetRendererActive(visible: true);
				}
			}
		}

		private void SwitchViewEditMode()
		{
			bool flag = ShouldShowToggle();
			_rightBottomRoot.SetActive(flag);
			global::Sekai.Mysekai.ContentList.SiteEditFixtureLayoutCountInfo fixtureLayoutCountInfo = _fixtureLayoutCountInfo;
			if (flag)
			{
				fixtureLayoutCountInfo.ChangeJointEditModeView();
			}
			else
			{
				fixtureLayoutCountInfo.ChangeNormalEditModeView();
			}
		}

		public void Dispose()
		{
		}
	}
}
