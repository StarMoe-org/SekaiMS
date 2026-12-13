using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.Mysekai.ContentList;
using Sekai.Mysekai.Inventory;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class ScreenLayerMysekaiCraft : global::Sekai.ScreenLayer
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.ContentList.CraftContentListSelector _contentListSelector;

		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.Inventory.CraftPreview _craftPreview;

		private global::Sekai.Mysekai.ContentList.CraftCellData _selectedCellData;

		private global::Sekai.Mysekai.ContentList.ContentListType selectedContent;

		private global::Sekai.ApiData.MasterMysekaiBlueprint _chashedBluePrint;

		private static global::Sekai.Mysekai.ContentList.ContentListType[] ContentListTypes => new global::Sekai.Mysekai.ContentList.ContentListType[4]
		{
			global::Sekai.Mysekai.ContentList.ContentListType.Craft,
			global::Sekai.Mysekai.ContentList.ContentListType.Tool,
			global::Sekai.Mysekai.ContentList.ContentListType.BirthdayAnniversaryCraft,
			global::Sekai.Mysekai.ContentList.ContentListType.LimitedCraft
		};

		protected override void OnBoot(global::Sekai.ScreenLayer.BootArgBase bootArg)
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.FixtureFilterSettingChanged, OnChangedFixtureFilterSetting);
			ExecuteHarvestLogData().Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask ExecuteHarvestLogData()
		{
			if (HarvestUserDataManager.Instance != null)
			{
				await HarvestUserDataManager.Instance.WaitHarvestSync();
			}
			ScreenBootDone();
		}

		protected override void OnInitComponent()
		{
			if (global::Sekai.ScreenManager.Instance.GetPrevUIScreenType() == global::Sekai.MenuScreenType.MysekaiCanvas)
			{
				_contentListSelector.UpdateCurrentCellDataList();
				_craftPreview.Refresh();
			}
			else
			{
				SetupContentList();
				SetupCraftPreview(_selectedCellData);
				global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_enter_crafttool");
			}
		}

		private void SetupContentList()
		{
			_contentListSelector.Setup(ContentListTypes, SelectContent);
			_contentListSelector.SetOnSearch(OnSearch);
			_contentListSelector.SetTabClickSe("se_mysekai_ui_select");
			_contentListSelector.OnSelectContentType = (int _) =>
			{
				if (selectedContent != ContentListTypes[_])
				{
					global::Sekai.Mysekai.ContentList.ContentListType contentListType2 = ContentListTypes[_];
					global::Sekai.Mysekai.ContentList.CraftContentListSelector contentListSelector2 = _contentListSelector;
					selectedContent = contentListType2;
					contentListSelector2.SelectFirstItem();
					SaveSelectedTopTab();
				}
			};
			global::Sekai.Mysekai.ContentList.ContentListType contentListType = _contentListSelector.SelectList.contentListType;
			global::Sekai.Mysekai.ContentList.CraftContentListSelector contentListSelector = _contentListSelector;
			selectedContent = contentListType;
			contentListSelector.SelectFirstItem();
			SetupMissionTargetForUpperTab();
		}

		private void SetupMissionTargetForUpperTab()
		{
			if (!MysekaiTutorialManager.IsTutorial || MysekaiMenuUIContent.TutorialEnableMission)
			{
				_contentListSelector.SetMissionTarget(0, global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MysekaiMissionRequireData.IsCraftFixture);
				_contentListSelector.SetMissionTarget(1, global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MysekaiMissionRequireData.IsCraftTool);
			}
		}

		private void SetupCraftPreview(global::Sekai.Mysekai.ContentList.CraftCellData cellData)
		{
			if (cellData != null)
			{
				global::Sekai.ApiData.MasterMysekaiBlueprint blueprint = cellData.Blueprint;
				global::Sekai.Mysekai.Inventory.CraftPreview craftPreview = _craftPreview;
				if (blueprint == null)
				{
					craftPreview.SetupEmpty();
				}
				else
				{
					craftPreview.Setup(blueprint, cellData.Term, Crafted, selectedContent).Forget();
				}
			}
			else
			{
				_craftPreview.SetupEmpty();
			}
		}

		private void Crafted()
		{
			global::Sekai.Mysekai.ContentList.ContentListBase selectList = _contentListSelector.SelectList;
			global::Sekai.Mysekai.ContentList.CraftContentList craftContentList = ((selectList is null) ? null : (selectList as global::Sekai.Mysekai.ContentList.CraftContentList));
			if (craftContentList == null)
			{
				global::CP.LogUtility.LogError("selectList Is Not CraftContentList.");
				return;
			}
			MysekaiMissionUtility.SetNoticeWait(isWait: false);
			SetupMissionTargetForUpperTab();
			craftContentList.RefreshSideTab();
			global::Sekai.Mysekai.Inventory.CraftPreview craftPreview = _craftPreview;
			if (IsRequireSortAfterCraft(craftPreview.Blueprint, craftPreview.CurrentTerm))
			{
				craftContentList.UpdateCellDataList();
				global::Sekai.Mysekai.Inventory.CraftPreview craftPreview2 = _craftPreview;
				RestoreSelectItem(craftPreview2.Blueprint, craftPreview2.CurrentTerm);
			}
			else
			{
				craftContentList.UpdateCells();
			}
		}

		private bool IsRequireSortAfterCraft(global::Sekai.ApiData.MasterMysekaiBlueprint masterMysekaiBlueprint, global::Sekai.ApiData.MasterMysekaiBlueprintTerm term)
		{
			if (MysekaiTutorialManager.IsTutorial)
			{
				return true;
			}
			return !MysekaiUserDataUtility.IsCanCraftAnyColor(masterMysekaiBlueprint, term);
		}

		private void RestoreSelectItem(global::Sekai.ApiData.MasterMysekaiBlueprint blueprint, global::Sekai.ApiData.MasterMysekaiBlueprintTerm term)
		{
			global::Sekai.Mysekai.ContentList.ContentListBase selectList = _contentListSelector.SelectList;
			global::Sekai.Mysekai.ContentList.CraftContentList craftContentList = ((selectList is null) ? null : (selectList as global::Sekai.Mysekai.ContentList.CraftContentList));
			if (craftContentList == null)
			{
				global::CP.LogUtility.LogError("selectList Is Not CraftContentList.");
				return;
			}
			int cellDataIndex = craftContentList.GetCellDataIndex(blueprint, term);
			if ((uint)cellDataIndex >> 31 << 31 == 0)
			{
				craftContentList.SyncSelectIndexWithoutNotify(cellDataIndex);
				_contentListSelector.SelectList.ListView.SetContentFirstIndex(cellDataIndex);
				UpdateSelectContent(cellDataIndex);
			}
		}

		private void SelectContent(global::Sekai.Mysekai.ContentList.ContentListBase contentListBase, object obj, int selectIndex)
		{
			if (!(contentListBase != _contentListSelector.SelectList))
			{
				if (obj != null)
				{
					_selectedCellData = obj as global::Sekai.Mysekai.ContentList.CraftCellData;
					global::Sekai.Mysekai.ContentList.CraftCellData craftCellData = obj as global::Sekai.Mysekai.ContentList.CraftCellData;
				}
				else
				{
					_selectedCellData = null;
				}
				SetupCraftPreview(_selectedCellData);
				if (!(_contentListSelector.SelectList == null))
				{
					UpdateSelectContent(selectIndex);
				}
			}
		}

		private void UpdateSelectContent(int selectIndex)
		{
			_contentListSelector.SelectList.OnExcuteAllCell((global::Sekai.UI.ListViewItem cell, int i) =>
			{
				if (cell is not null && cell is global::Sekai.Mysekai.ContentList.CraftThumbnailViewItem)
				{
					global::Sekai.Mysekai.ContentList.CraftThumbnailViewItem craftThumbnailViewItem = cell as global::Sekai.Mysekai.ContentList.CraftThumbnailViewItem;
					int num = selectIndex;
					craftThumbnailViewItem.SetSelected(craftThumbnailViewItem.CurrentIndex == num);
				}
			});
		}

		private MysekaiFixtureFilteredData.SearchTargetType GetSearchTargetType()
		{
			return global::Sekai.Mysekai.ContentList.CraftContentList.GetSearchTargetType(selectedContent);
		}

		private void OnSearch()
		{
			MysekaiFixtureTagUtility.ShowMysekaiFixtureSearchDialog(ApplyFixtureFilter, isShowNotCreatedFilter: true, global::Sekai.Mysekai.ContentList.CraftContentList.GetSearchTargetType(selectedContent));
		}

		private void ApplyFixtureFilter()
		{
			_contentListSelector.UpdateListViewAll();
			_contentListSelector.SelectFirstItem();
		}

		private void OnChangedFixtureFilterSetting(MysekaiEventDataBase eventDataBase)
		{
			if (eventDataBase != null && eventDataBase is FixtureFilterSettingChangedEventData)
			{
				FixtureFilterSettingChangedEventData fixtureFilterSettingChangedEventData = eventDataBase as FixtureFilterSettingChangedEventData;
				MysekaiFixtureFilteredData.SaveToStorage(fixtureFilterSettingChangedEventData.FixtureFilteredData, global::Sekai.Mysekai.ContentList.CraftContentList.GetSearchTargetType(selectedContent));
				ApplyFixtureFilter();
			}
		}

		private void SaveSelectedTopTab()
		{
			switch (selectedContent)
			{
			case global::Sekai.Mysekai.ContentList.ContentListType.BirthdayAnniversaryCraft:
				SaveCheckedBirthdayPartyCraft();
				break;
			case global::Sekai.Mysekai.ContentList.ContentListType.LimitedCraft:
				SaveCheckedLimitedTermCraft();
				break;
			}
		}

		private void SaveCheckedBirthdayPartyCraft()
		{
			global::Sekai.ApiData.MasterBirthdayParty[] currentMasterBirthdayPartyByMysekaiLoginTime = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetCurrentMasterBirthdayPartyByMysekaiLoginTime();
			if (currentMasterBirthdayPartyByMysekaiLoginTime.IsNullOrEmpty())
			{
				return;
			}
			global::Sekai.ApplicationLocalSettings applicationLocalSettings = global::Sekai.ApplicationLocalSettings.LoadFromStorage();
			int num = currentMasterBirthdayPartyByMysekaiLoginTime.Length;
			if (num >= 1)
			{
				int num2 = 0;
				long num3 = 0L;
				bool flag = false;
				while (true)
				{
					if ((uint)num2 >= (uint)num)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					if (applicationLocalSettings == null)
					{
						throw new global::System.NullReferenceException();
					}
					global::Sekai.ApiData.MasterBirthdayParty masterBirthdayParty = currentMasterBirthdayPartyByMysekaiLoginTime[(nint)num3];
					if (!applicationLocalSettings.HasCheckedBirthdayPartyCraftList.Contains(masterBirthdayParty.id))
					{
						applicationLocalSettings.HasCheckedBirthdayPartyCraftList.Add(masterBirthdayParty.id);
						flag = true;
					}
					num = currentMasterBirthdayPartyByMysekaiLoginTime.Length;
					if (num2 + 1 >= num)
					{
						break;
					}
					num3 = (uint)(num2 + 1);
					num2++;
				}
				if (!flag)
				{
					_contentListSelector.ShowBirthdayAnniversaryBadgeIfNeeded();
					return;
				}
				applicationLocalSettings.SaveToStorage();
			}
			_contentListSelector.ShowBirthdayAnniversaryBadgeIfNeeded();
		}

		private void SaveCheckedLimitedTermCraft()
		{
			global::Sekai.ApiData.MasterMysekaiBlueprintTerm[] mysekaiBlueprintsTermInSession = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiBlueprintsTermInSession(global::Sekai.MysekaiBlueprintTermTabType.limited_term);
			if (!mysekaiBlueprintsTermInSession.IsNullOrEmpty())
			{
				global::Sekai.ApplicationLocalSettings applicationLocalSettings = global::Sekai.ApplicationLocalSettings.LoadFromStorage();
				global::System.Collections.Generic.List<int> list = mysekaiBlueprintsTermInSession.Select((global::Sekai.ApiData.MasterMysekaiBlueprintTerm term) => term.id).ToList();
				if (!list.SequenceEqual(applicationLocalSettings.HasCheckedMysekaiBlueprintTermCraftList))
				{
					applicationLocalSettings.HasCheckedMysekaiBlueprintTermCraftList = list;
					applicationLocalSettings.SaveToStorage();
				}
				_contentListSelector.ShowLimitedTermCraftBadgeIfNeeded();
			}
		}

		protected override void OnScreenStart()
		{
		}

		protected override void OnFinishStartAnimation()
		{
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
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.FixtureFilterSettingChanged, OnChangedFixtureFilterSetting);
			if (global::Sekai.ScreenManager.Instance.GetNextUIScreenType() != global::Sekai.MenuScreenType.MysekaiCanvas)
			{
				_craftPreview.Release();
				_contentListSelector.Dispose();
			}
		}

		protected override void OnExitScene()
		{
		}
	}
}
