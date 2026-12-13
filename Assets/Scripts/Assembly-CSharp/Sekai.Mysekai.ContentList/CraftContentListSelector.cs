using System;
using CP;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai.ContentList
{
	public class CraftContentListSelector : ContentListSelector
	{
		private const int SMALL_MISSION_ICON_ACTIVE_TAB_COUNT = 4;

		private const float SMALL_MISSION_ICON_SCALE = 0.8f;

		private const float DEFAULT_MISSION_ICON_SCALE = 1f;

		private static readonly global::UnityEngine.Vector2 SMALL_MISSION_ICON_POSITION_OFFSET = new global::UnityEngine.Vector2
		{
			x = 4f,
			y = 4f
		};

		private static readonly global::UnityEngine.Vector2 DEFAULT_MISSION_ICON_POSITION_OFFSET = global::UnityEngine.Vector2.zero;

		public override void Setup(ContentListType[] tabGroupTypes, global::System.Action<global::Sekai.Mysekai.ContentList.ContentListBase, object, int> selectContent, bool isCalcColumnCount = true, global::System.Action onSelectNull = null, global::System.Action onSelectGenreTab = null)
		{
			Initialize(tabGroupTypes);
			ContentListBase[] listViews = _listViews;
			if (listViews.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					listViews[(nint)num].OnClickListViewCellAction = selectContent;
					if (num2 + 1 >= listViews.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
			}
			SetTabCellHorizontalFitUnconstrained();
			SetupBirthdayAnniversaryTabCell(tabGroupTypes);
			SetupLimitedTermTabCell(tabGroupTypes);
			ApplyMissionIconSizeByActiveTabCount();
			_upperTabGroup.RefreshLines();
		}

		private void ApplyMissionIconSizeByActiveTabCount()
		{
			ContentListSelectorCell[] cells = _cells;
			if (cells == null)
			{
				return;
			}
			int num = cells.Count((ContentListSelectorCell cell) => cell != null && cell.gameObject.activeSelf);
			ContentListSelectorCell[] cells2 = _cells;
			if (cells2.Length < 1)
			{
				return;
			}
			global::UnityEngine.Vector2 sMALL_MISSION_ICON_POSITION_OFFSET = SMALL_MISSION_ICON_POSITION_OFFSET;
			global::UnityEngine.Vector2 dEFAULT_MISSION_ICON_POSITION_OFFSET = DEFAULT_MISSION_ICON_POSITION_OFFSET;
			long num2 = 0L;
			while (true)
			{
				ContentListSelectorCell contentListSelectorCell = cells2[(nint)num2];
				if (contentListSelectorCell is not null)
				{
					contentListSelectorCell.SetMissionIconScale((num != 4) ? 1f : 0.8f);
					contentListSelectorCell?.SetMissionIconPositionOffset((num != 4) ? dEFAULT_MISSION_ICON_POSITION_OFFSET : sMALL_MISSION_ICON_POSITION_OFFSET);
				}
				if (num2 + 1L >= cells2.Length)
				{
					break;
				}
				num2++;
			}
		}

		private void SetupBirthdayAnniversaryTabCell(ContentListType[] tabGroupTypes)
		{
			int num = tabGroupTypes.IndexOf(ContentListType.BirthdayAnniversaryCraft);
			if (num == -1)
			{
				return;
			}
			bool active;
			int num2;
			if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiBlueprintsTermInSession(global::Sekai.MysekaiBlueprintTermTabType.birthday_anniversary).IsNullOrEmpty())
			{
				active = false;
				num2 = 0;
			}
			else
			{
				bool isTutorial = global::Sekai.Mysekai.MysekaiTutorialManager.IsTutorial;
				bool flag = !isTutorial;
				num2 = ((!isTutorial) ? 1 : 0) & 1;
				active = flag;
			}
			_upperTabGroup.SelectorCells[num].SetActive(active);
			if (num2 != 0)
			{
				ShowBirthdayAnniversaryBadgeIfNeeded();
				return;
			}
			SetMissionTarget(num, isMission: false);
			global::Sekai.UI.UIPartsTabGroup upperTabGroup = _upperTabGroup;
			if (upperTabGroup.CurrentSelectedIndex == num)
			{
				upperTabGroup.SetSelectedIndex(0);
				_upperTabGroup.OnSelectCell?.Invoke(0);
			}
		}

		private void SetupLimitedTermTabCell(ContentListType[] tabGroupTypes)
		{
			int num = tabGroupTypes.IndexOf(ContentListType.LimitedCraft);
			if (num == -1)
			{
				return;
			}
			bool active;
			int num2;
			if (global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiBlueprintsTermInSession(global::Sekai.MysekaiBlueprintTermTabType.limited_term).IsNullOrEmpty())
			{
				active = false;
				num2 = 0;
			}
			else
			{
				bool isTutorial = global::Sekai.Mysekai.MysekaiTutorialManager.IsTutorial;
				bool flag = !isTutorial;
				num2 = ((!isTutorial) ? 1 : 0) & 1;
				active = flag;
			}
			_upperTabGroup.SelectorCells[num].SetActive(active);
			if (num2 != 0)
			{
				ShowLimitedTermCraftBadgeIfNeeded();
				return;
			}
			SetMissionTarget(num, isMission: false);
			global::Sekai.UI.UIPartsTabGroup upperTabGroup = _upperTabGroup;
			if (upperTabGroup.CurrentSelectedIndex == num)
			{
				upperTabGroup.SetSelectedIndex(0);
				_upperTabGroup.OnSelectCell?.Invoke(0);
			}
		}

		public void SetMissionTarget(int index, bool isMission)
		{
			ContentListSelectorCell[] cells = _cells;
			if (cells.Length > index)
			{
				cells[index].SetMission(isMission);
			}
		}

		public void UpdateCurrentCellDataList()
		{
			ContentListBase selectList = SelectList;
			if (selectList is not null && selectList is CraftContentList)
			{
				(selectList as CraftContentList).UpdateCellDataList();
			}
		}

		protected override void PreInitializeContentList(ContentListBase contentList)
		{
			CraftContentList list;
			if (contentList is not null)
			{
				list = contentList as CraftContentList;
				if (contentList is CraftContentList)
				{
					CraftContentList craftContentList = contentList as CraftContentList;
				}
			}
			else
			{
				list = null;
			}
			list?.SetOnSelectGenreTab(() =>
			{
				list.SetupTagFilteredBalloon();
			});
		}

		public void SelectFirstItem()
		{
			GetContentList<CraftContentList>(SelectTagGroupType).SelectFirstItem();
		}

		public void ShowBirthdayAnniversaryBadgeIfNeeded()
		{
			int num = _tabGroupTypes.IndexOf(ContentListType.BirthdayAnniversaryCraft);
			if (num == -1)
			{
				return;
			}
			SetMissionTarget(num, isMission: false);
			global::Sekai.ApiData.MasterBirthdayParty[] currentMasterBirthdayPartyByMysekaiLoginTime = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetCurrentMasterBirthdayPartyByMysekaiLoginTime();
			if (currentMasterBirthdayPartyByMysekaiLoginTime.IsNullOrEmpty())
			{
				return;
			}
			global::Sekai.ApplicationLocalSettings applicationLocalSettings = global::Sekai.ApplicationLocalSettings.LoadFromStorage();
			if (!applicationLocalSettings.HasCheckedBirthdayPartyCraftList.IsNullOrEmpty())
			{
				if (currentMasterBirthdayPartyByMysekaiLoginTime.Length < 1)
				{
					return;
				}
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					global::Sekai.ApiData.MasterBirthdayParty masterBirthdayParty = currentMasterBirthdayPartyByMysekaiLoginTime[(nint)num2];
					if (!applicationLocalSettings.HasCheckedBirthdayPartyCraftList.Contains(masterBirthdayParty.id))
					{
						SetMissionTarget(num, isMission: true);
						break;
					}
					if (num3 + 1 >= currentMasterBirthdayPartyByMysekaiLoginTime.Length)
					{
						break;
					}
					num2 = (uint)(num3 + 1);
					num3++;
				}
			}
			else
			{
				SetMissionTarget(num, isMission: true);
			}
		}

		public void ShowLimitedTermCraftBadgeIfNeeded()
		{
			int num = _tabGroupTypes.IndexOf(ContentListType.LimitedCraft);
			if (num == -1)
			{
				return;
			}
			SetMissionTarget(num, isMission: false);
			global::Sekai.ApiData.MasterMysekaiBlueprintTerm[] mysekaiBlueprintsTermInSession = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiBlueprintsTermInSession(global::Sekai.MysekaiBlueprintTermTabType.limited_term);
			if (mysekaiBlueprintsTermInSession.IsNullOrEmpty())
			{
				return;
			}
			global::Sekai.ApplicationLocalSettings applicationLocalSettings = global::Sekai.ApplicationLocalSettings.LoadFromStorage();
			if (!applicationLocalSettings.HasCheckedMysekaiBlueprintTermCraftList.IsNullOrEmpty())
			{
				if (mysekaiBlueprintsTermInSession.Length < 1)
				{
					return;
				}
				long num2 = 0L;
				int num3 = 0;
				while (true)
				{
					global::Sekai.ApiData.MasterMysekaiBlueprintTerm masterMysekaiBlueprintTerm = mysekaiBlueprintsTermInSession[(nint)num2];
					if (!applicationLocalSettings.HasCheckedMysekaiBlueprintTermCraftList.Contains(masterMysekaiBlueprintTerm.id))
					{
						SetMissionTarget(num, isMission: true);
						break;
					}
					if (num3 + 1 >= mysekaiBlueprintsTermInSession.Length)
					{
						break;
					}
					num2 = (uint)(num3 + 1);
					num3++;
				}
			}
			else
			{
				SetMissionTarget(num, isMission: true);
			}
		}
	}
}
