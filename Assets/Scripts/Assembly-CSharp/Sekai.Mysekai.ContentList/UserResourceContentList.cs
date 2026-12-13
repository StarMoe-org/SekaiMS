using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using CP.Extensions;
using Sekai.ApiData;
using Sekai.Constants;
using Sekai.CustomProfile;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai.ContentList
{
	public class UserResourceContentList : ContentListBase, IContentList<global::Sekai.UserResource>
	{
		public enum ViewType
		{
			Default,
			Placeable,
			InPlaced
		}

		[global::UnityEngine.SerializeField]
		private ContentListSortDropDown _sortDropdown;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.UIPartsLeftTabListController _tabListController;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomTextMesh _nothingText;

		private global::System.Collections.Generic.List<global::Sekai.UserResource> cellDataList;

		private global::System.Collections.Generic.List<global::Sekai.UserResource> cellDatas;

		public global::System.Action<global::Sekai.UI.ListViewItem, int> OnCreateCellEvent;

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.UserResourceSelectData> _backupSelectingUserResourceData = new global::System.Collections.Generic.List<global::Sekai.Mysekai.UserResourceSelectData>();

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.ContentList.ContentTabViewData> tabCellDataList;

		private ContentTabViewData selectTabCellData;

		private ViewType _viewType;

		private global::System.Action<bool, int> _isCanRecycle;

		private global::System.Action<global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData, global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData> _onSelectGenreTab;

		private int _selectIndex;

		public global::System.Collections.Generic.IReadOnlyList<global::Sekai.UserResource> CellDataList => cellDataList;

		public override void Initialize()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.UserResourceSelectData> backupSelectingUserResourceData = _backupSelectingUserResourceData;
			int count = backupSelectingUserResourceData.Count;
			backupSelectingUserResourceData.Clear();
			base.Initialize();
			_sortDropdown.Initialize(contentListType, UpdateCellDataList, new SortType[4]
			{
				SortType.Get,
				SortType.Sequence,
				SortType.Count,
				SortType.AlphabeticalOrder
			});
			InitListTab();
			UpdateView();
		}

		public void SetViewType(ViewType viewType)
		{
			_viewType = viewType;
		}

		public override void UpdateView()
		{
			base.UpdateView();
			InitListView();
			UpdateCellDataList(_sortDropdown.SortType, _sortDropdown.SortOrderBy);
		}

		public void UpdateCells()
		{
			InitListView();
			UpdateCellDataList(_sortDropdown.SortType, _sortDropdown.SortOrderBy);
		}

		public void SetIsCanRecycle(global::System.Action<bool, int> siCanRecycle)
		{
			_isCanRecycle = siCanRecycle;
		}

		private void InitListView()
		{
			cellDatas = global::Sekai.UserResourceFactory.GetUserResources(contentListType);
			if (cellDataList == null)
			{
				cellDataList = new global::System.Collections.Generic.List<global::Sekai.UserResource>();
			}
			base.listView.OnInstantiate = OnInstantiate;
			global::System.Action<global::Sekai.UI.ListViewItem, int> action = OnCreateCellEvent;
			global::Sekai.UI.ListView listView = base.listView;
			if (action == null)
			{
				action = OnCreateCell;
			}
			listView.OnCreateCell = action;
			global::System.Collections.Generic.List<global::Sekai.UserResource> list = cellDataList;
			base.listView.CreateViewItem(list.Count);
			base.listView.ScrollRect.OnBeginDragEvent = () =>
			{
				_tabListController.HideSubTabList();
			};
			ResetListViewContentPosition();
		}

		private void InitListTab()
		{
			tabCellDataList = GenerateTabCellDataList(contentListType);
			selectTabCellData = tabCellDataList.First();
			_tabListController.OnSelectCell = OnSelectCellTabList;
			global::System.Collections.Generic.List<global::Sekai.Mysekai.ContentList.ContentTabViewData> list = tabCellDataList;
			_tabListController.Initialize(list.ToArray(), selectTabCellData);
			_tabListController.SetDisplayingSubTab(isActive: false);
		}

		public override void UpdateCellDataList()
		{
			UpdateCellDataList(_sortDropdown.SortType, _sortDropdown.SortOrderBy);
		}

		protected override void UpdateCellDataList(SortType sortType, global::Sekai.SortOrderBy sortOrder)
		{
			global::System.Collections.Generic.List<global::Sekai.UserResource> collection = SortCellDataList(GetFilteredCellDataList(cellDatas), sortType, sortOrder);
			cellDataList = new global::System.Collections.Generic.List<global::Sekai.UserResource>();
			cellDataList.AddRange(collection);
			global::System.Collections.Generic.List<global::Sekai.UserResource> list = cellDataList;
			listView.CreateViewItem(list?.Count ?? 0);
			SetNothingMessage();
		}

		protected virtual global::System.Collections.Generic.List<global::Sekai.UserResource> GetFilteredCellDataList(global::System.Collections.Generic.List<global::Sekai.UserResource> cellDatas)
		{
			if (cellDatas.IsNullOrEmpty())
			{
				return new global::System.Collections.Generic.List<global::Sekai.UserResource>();
			}
			return (from data in cellDatas.Where(CheckFilter)
				where data.quantity > 0
				select data).ToList();
		}

		private bool CheckFilter(global::Sekai.UserResource sort)
		{
			if (selectTabCellData == null)
			{
				return true;
			}
			ContentListType contentListType = base.contentListType;
			if ((uint)contentListType <= 20u)
			{
				switch (contentListType)
				{
				case ContentListType.RecordJacket:
					return CheckFilterRecordJacket(sort);
				case ContentListType.Penlight:
					return CheckFilterPenlight(sort);
				case ContentListType.Collection:
					return CheckFilterCollection(sort);
				case ContentListType.Tool:
					return CheckFilterTool(sort);
				case ContentListType.Item:
					return CheckFilterItem(sort);
				case ContentListType.Material:
					return CheckFilterMaterial(sort);
				case ContentListType.Road:
				case ContentListType.Fence:
				case ContentListType.SiteEnvironment:
					break;
				default:
					return true;
				}
			}
			throw new global::System.ArgumentOutOfRangeException();
		}

		private bool CheckFilterMaterial(global::Sekai.UserResource sort)
		{
			global::Sekai.ApiData.MasterMysekaiMaterial master = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiMaterial(sort.resourceId);
			if (master == null)
			{
				return false;
			}
			if (selectTabCellData.ids.Any((int v) => v == -1))
			{
				return true;
			}
			if (selectTabCellData.ids.Any((int v) => v == 5))
			{
				return !tabCellDataList.Any((ContentTabViewData v) => v.ids.Any((int id) => master.MysekaiMaterialType == (global::Sekai.MysekaiMaterialType)id));
			}
			return selectTabCellData.ids.Any((int v) => master.MysekaiMaterialType == (global::Sekai.MysekaiMaterialType)v);
		}

		private bool CheckFilterTool(global::Sekai.UserResource sort)
		{
			global::Sekai.ApiData.MasterMysekaiTool master = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiTool(sort.resourceId);
			global::Sekai.ApiData.MasterMysekaiTool masterMysekaiTool = master;
			if (masterMysekaiTool != null)
			{
				if (selectTabCellData.ids.Any((int id) => id == -1))
				{
					return masterMysekaiTool != null;
				}
				return selectTabCellData.ids.Any((int id) => master.MysekaiToolType == (global::Sekai.MysekaiToolType)id);
			}
			return masterMysekaiTool != null;
		}

		private bool CheckFilterCollection(global::Sekai.UserResource sort)
		{
			global::Sekai.CustomProfile.MasterResource masterResource = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileResourcesTable[Sekai.CustomProfile.ResourceType.collection].FirstOrDefault((global::Sekai.CustomProfile.MasterResource item) =>
			{
				global::Sekai.UserResource userResource = sort;
				return item.id == userResource.resourceId;
			});
			if (masterResource == null)
			{
				return false;
			}
			if (masterResource.customProfileResourceCollectionType != null)
			{
				global::Sekai.ApiData.MasterCustomProfileCollectionResourceUnit mysekaiCustomProfileCollectionResourceUnit = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiCustomProfileCollectionResourceUnit(sort.resourceId);
				if (mysekaiCustomProfileCollectionResourceUnit == null)
				{
					return false;
				}
				global::Sekai.UnitType unitType = mysekaiCustomProfileCollectionResourceUnit.unit.TryGetEnum<global::Sekai.UnitType>();
				if (selectTabCellData.ids.Any((int id) => id == 1))
				{
					return true;
				}
				return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetUnitProfileTabs().FirstOrDefault((global::Sekai.MasterUnitProfile x) =>
				{
					ContentTabViewData contentTabViewData = selectTabCellData;
					return x.unitName == contentTabViewData.name;
				}).unit.TryGetEnum<global::Sekai.UnitType>() == unitType;
			}
			return false;
		}

		private bool CheckFilterPenlight(global::Sekai.UserResource sort)
		{
			global::Sekai.ApiData.MasterPenlightUnit mysekaiPenlightUnit = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiPenlightUnit(sort.resourceId);
			if (mysekaiPenlightUnit != null)
			{
				global::Sekai.UnitType unitType = mysekaiPenlightUnit.unit.TryGetEnum<global::Sekai.UnitType>();
				if (selectTabCellData.ids.Any((int id) => id == 1))
				{
					return mysekaiPenlightUnit != null;
				}
				return global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetUnitProfileTabs().FirstOrDefault((global::Sekai.MasterUnitProfile x) =>
				{
					ContentTabViewData contentTabViewData = selectTabCellData;
					return x.unitName == contentTabViewData.name;
				}).unit.TryGetEnum<global::Sekai.UnitType>() == unitType;
			}
			return mysekaiPenlightUnit != null;
		}

		private bool CheckFilterRecordJacket(global::Sekai.UserResource sort)
		{
			global::Sekai.MasterMusicAll masterMusicAll = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicAll(sort.resourceId);
			if (masterMusicAll != null)
			{
				if (selectTabCellData.ids.Any((int id) => id == 1))
				{
					return masterMusicAll != null;
				}
				global::Sekai.MusicTag musicTagByCategoryType = global::Sekai.MusicUtility.GetMusicTagByCategoryType(global::Sekai.MusicUtility.GetCategoryTypeByUnitType(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetUnitProfileTabs().FirstOrDefault((global::Sekai.MasterUnitProfile x) =>
				{
					ContentTabViewData contentTabViewData = selectTabCellData;
					return x.unitName == contentTabViewData.name;
				}).unit.TryGetEnum<global::Sekai.UnitType>()));
				global::Sekai.MasterMusicTag[] masterMusicTags = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMusicTags(musicTagByCategoryType);
				int MusicId = sort.resourceId;
				return masterMusicTags.Any((global::Sekai.MasterMusicTag x) => x.musicId == MusicId);
			}
			return masterMusicAll != null;
		}

		private bool CheckFilterItem(global::Sekai.UserResource sort)
		{
			global::Sekai.ApiData.MasterMysekaiItem master = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiItem(sort.resourceId);
			if (master != null)
			{
				global::System.Collections.Generic.List<int> ids = selectTabCellData.ids;
				if (ids.Count >= 1)
				{
					return ids.Any((int v) => master.MysekaiItemType == (global::Sekai.MysekaiItemType)v);
				}
				return true;
			}
			return false;
		}

		protected virtual global::System.Collections.Generic.List<global::Sekai.UserResource> SortCellDataList(global::System.Collections.Generic.List<global::Sekai.UserResource> sortList, SortType sortType, global::Sekai.SortOrderBy sortOrder)
		{
			global::System.Linq.IOrderedEnumerable<global::Sekai.UserResource> source2;
			if ((uint)sortType <= 4u)
			{
				global::System.Linq.IOrderedEnumerable<global::Sekai.UserResource> source;
				switch (sortType)
				{
				case SortType.AlphabeticalOrder:
					source = sortList.OrderBy(GetSortTypeAlphabeticalOrderOrderValue);
					goto IL_00e0;
				case SortType.Count:
					source = sortList.OrderBy(GetSortTypeCountOrderValue);
					goto IL_00e0;
				case SortType.Get:
					{
						source = sortList.OrderBy(GetSortTypeGetOrderValue);
						goto IL_00e0;
					}
					IL_00e0:
					source2 = source.ThenBy(GetSortTypeDefaultOrderValue);
					goto IL_014b;
				}
			}
			else
			{
				global::CP.LogUtility.LogError("対応しないsortTypeが選ばれました");
			}
			source2 = sortList.OrderBy(GetSortTypeDefaultOrderValue);
			IL_014b:
			global::System.Collections.Generic.List<global::Sekai.UserResource> list = source2.ToList();
			if (sortOrder != global::Sekai.SortOrderBy.Asc)
			{
				return global::System.Linq.Enumerable.Reverse(list).ToList();
			}
			return list;
		}

		private int GetSortTypeDefaultOrderValue(global::Sekai.UserResource sort)
		{
			if (selectTabCellData != null)
			{
				ContentListType contentListType = base.contentListType;
				if ((uint)contentListType > 20u)
				{
					throw new global::System.ArgumentOutOfRangeException();
				}
				global::Sekai.MasterCard masterCard;
				global::Sekai.MasterPenlight masterPenlight;
				global::Sekai.CustomProfile.MasterResource masterResource;
				global::Sekai.ApiData.MasterMysekaiTool mysekaiTool;
				global::Sekai.ApiData.MasterMysekaiItem mysekaiItem;
				global::Sekai.ApiData.MasterMysekaiMaterial masterMysekaiMaterial;
				switch (contentListType)
				{
				default:
					return int.MaxValue;
				case ContentListType.OutDoor:
					return int.MaxValue;
				case ContentListType.Floor:
					return int.MaxValue;
				case ContentListType.Wall:
					return int.MaxValue;
				case ContentListType.Preset:
					return int.MaxValue;
				case ContentListType.Fixture:
					return int.MaxValue;
				case ContentListType.Photo:
					return int.MaxValue;
				case ContentListType.AvatarFullSet:
					return int.MaxValue;
				case ContentListType.AvatarCostume:
					return int.MaxValue;
				case ContentListType.AvatarAccessory:
					return int.MaxValue;
				case ContentListType.Craft:
					return int.MaxValue;
				case ContentListType.Honor:
					break;
				case ContentListType.Member:
					masterCard = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCard(sort.resourceId);
					if (masterCard == null)
					{
						return int.MaxValue;
					}
					return masterCard.seq;
				case ContentListType.RecordJacket:
				{
					global::Sekai.Mysekai.MysekaiMusicRecordModel mysekaiMusicRecordModel;
					try
					{
						mysekaiMusicRecordModel = new global::Sekai.Mysekai.MysekaiMusicRecordModel(sort.resourceId);
					}
					catch (global::System.Exception exception)
					{
						global::CP.LogUtility.LogException(exception);
						return 0;
					}
					return mysekaiMusicRecordModel.Seq;
				}
				case ContentListType.Penlight:
					masterPenlight = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterPenlight(sort.resourceId);
					if (masterPenlight == null)
					{
						return int.MaxValue;
					}
					return masterPenlight.seq;
				case ContentListType.Collection:
					masterResource = global::Sekai.CustomProfile.CustomProfileUtility.GetAllCollectionMasterData().FirstOrDefault((global::Sekai.CustomProfile.MasterResource x) =>
					{
						global::Sekai.UserResource userResource = sort;
						return x.id == userResource.resourceId;
					});
					if (masterResource == null)
					{
						return int.MaxValue;
					}
					return masterResource.seq;
				case ContentListType.Tool:
					mysekaiTool = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiTool(sort.resourceId);
					if (mysekaiTool == null)
					{
						return int.MaxValue;
					}
					return mysekaiTool.seq;
				case ContentListType.Item:
					mysekaiItem = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiItem(sort.resourceId);
					if (mysekaiItem == null)
					{
						return int.MaxValue;
					}
					return mysekaiItem.seq;
				case ContentListType.Material:
					masterMysekaiMaterial = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiMaterial(sort.resourceId);
					if (masterMysekaiMaterial == null)
					{
						return int.MaxValue;
					}
					return masterMysekaiMaterial.seq;
				case ContentListType.Road:
				case ContentListType.Fence:
				case ContentListType.SiteEnvironment:
					throw new global::System.ArgumentOutOfRangeException();
				}
				global::Sekai.MasterHonor masterHonor = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterHonor(sort.resourceId);
				if (masterHonor != null)
				{
					return masterHonor.seq;
				}
			}
			return int.MaxValue;
		}

		private long GetSortTypeGetOrderValue(global::Sekai.UserResource sort)
		{
			if (selectTabCellData != null)
			{
				ContentListType contentListType = base.contentListType;
				if ((uint)contentListType <= 20u)
				{
					switch (contentListType)
					{
					case ContentListType.Collection:
						return long.MaxValue;
					case ContentListType.Penlight:
						return long.MaxValue;
					case ContentListType.RecordJacket:
						return long.MaxValue;
					case ContentListType.Member:
						return long.MaxValue;
					case ContentListType.Photo:
						return long.MaxValue;
					case ContentListType.Honor:
						return long.MaxValue;
					case ContentListType.AvatarFullSet:
						return long.MaxValue;
					case ContentListType.AvatarCostume:
						return long.MaxValue;
					case ContentListType.AvatarAccessory:
						return long.MaxValue;
					case ContentListType.Tool:
						return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiTools.FirstOrDefault((global::Sekai.ApiData.UserMysekaiTool v) =>
						{
							global::Sekai.UserResource userResource = sort;
							return v.mysekaiToolId == userResource.resourceId;
						})?.lastObtainedAt ?? long.MaxValue;
					case ContentListType.Item:
						return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiItems.FirstOrDefault((global::Sekai.ApiData.UserMysekaiItem v) =>
						{
							global::Sekai.UserResource userResource = sort;
							return v.mysekaiItemId == userResource.resourceId;
						})?.lastObtainedAt ?? long.MaxValue;
					case ContentListType.Material:
						return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiMaterials.FirstOrDefault((global::Sekai.ApiData.UserMysekaiMaterial v) =>
						{
							global::Sekai.UserResource userResource = sort;
							return v.mysekaiMaterialId == userResource.resourceId;
						})?.lastObtainedAt ?? long.MaxValue;
					default:
						return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiFixtures.FirstOrDefault((global::Sekai.ApiData.UserMysekaiFixture v) =>
						{
							global::Sekai.UserResource userResource = sort;
							return v.mysekaiFixtureId == userResource.resourceId;
						})?.lastObtainedAt ?? long.MaxValue;
					case ContentListType.Road:
					case ContentListType.Fence:
					case ContentListType.Preset:
					case ContentListType.SiteEnvironment:
						break;
					}
				}
				throw new global::System.ArgumentOutOfRangeException();
			}
			return long.MaxValue;
		}

		private int GetSortTypeCountOrderValue(global::Sekai.UserResource sort)
		{
			if (selectTabCellData != null)
			{
				ContentListType contentListType = base.contentListType;
				if ((uint)contentListType <= 20u)
				{
					switch (contentListType)
					{
					case ContentListType.Penlight:
						return int.MaxValue;
					case ContentListType.RecordJacket:
						return int.MaxValue;
					case ContentListType.Member:
						return int.MaxValue;
					case ContentListType.Photo:
						return int.MaxValue;
					case ContentListType.Honor:
						return int.MaxValue;
					case ContentListType.AvatarFullSet:
						return int.MaxValue;
					case ContentListType.AvatarCostume:
						return int.MaxValue;
					case ContentListType.AvatarAccessory:
						return int.MaxValue;
					case ContentListType.Collection:
					{
						global::Sekai.CustomProfile.UserCustomProfileResource userCustomProfileResource = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userCustomProfileResources.FirstOrDefault((global::Sekai.CustomProfile.UserCustomProfileResource v) =>
						{
							global::Sekai.UserResource userResource = sort;
							return v.customProfileResourceId == userResource.resourceId;
						});
						if (userCustomProfileResource == null)
						{
							goto IL_0382;
						}
						return userCustomProfileResource.quantity;
					}
					case ContentListType.Tool:
					{
						global::Sekai.ApiData.UserMysekaiTool userMysekaiTool = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiTools.FirstOrDefault((global::Sekai.ApiData.UserMysekaiTool v) =>
						{
							global::Sekai.UserResource userResource = sort;
							return v.mysekaiToolId == userResource.resourceId;
						});
						if (userMysekaiTool == null)
						{
							goto IL_0382;
						}
						return userMysekaiTool.quantity;
					}
					case ContentListType.Item:
					{
						global::Sekai.ApiData.UserMysekaiItem userMysekaiItem = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiItems.FirstOrDefault((global::Sekai.ApiData.UserMysekaiItem v) =>
						{
							global::Sekai.UserResource userResource = sort;
							return v.mysekaiItemId == userResource.resourceId;
						});
						if (userMysekaiItem == null)
						{
							goto IL_0382;
						}
						return userMysekaiItem.quantity;
					}
					case ContentListType.Material:
					{
						global::Sekai.ApiData.UserMysekaiMaterial userMysekaiMaterial = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiMaterials.FirstOrDefault((global::Sekai.ApiData.UserMysekaiMaterial v) =>
						{
							global::Sekai.UserResource userResource = sort;
							return v.mysekaiMaterialId == userResource.resourceId;
						});
						if (userMysekaiMaterial == null)
						{
							goto IL_0382;
						}
						return userMysekaiMaterial.quantity;
					}
					default:
					{
						global::Sekai.ApiData.UserMysekaiFixture userMysekaiFixture = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiFixtures.FirstOrDefault((global::Sekai.ApiData.UserMysekaiFixture v) =>
						{
							global::Sekai.UserResource userResource = sort;
							return v.mysekaiFixtureId == userResource.resourceId;
						});
						if (userMysekaiFixture == null)
						{
							goto IL_0382;
						}
						return userMysekaiFixture.quantity;
					}
					case ContentListType.Road:
					case ContentListType.Fence:
					case ContentListType.Preset:
					case ContentListType.SiteEnvironment:
						break;
						IL_0382:
						return int.MinValue;
					}
				}
				throw new global::System.ArgumentOutOfRangeException();
			}
			return int.MaxValue;
		}

		private string GetSortTypeAlphabeticalOrderOrderValue(global::Sekai.UserResource sort)
		{
			if (selectTabCellData != null)
			{
				ContentListType contentListType = base.contentListType;
				if ((uint)contentListType <= 20u)
				{
					string text;
					switch (contentListType)
					{
					case ContentListType.Honor:
					{
						Sekai.Constants.ResourceType resourceType = sort.ResourceType;
						global::Sekai.MasterDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance;
						int resourceId = sort.resourceId;
						if (resourceType == Sekai.Constants.ResourceType.bonds_honor)
						{
							global::Sekai.MasterBondsHonor masterBondsHonor = instance.GetMasterBondsHonor(resourceId);
							if (masterBondsHonor == null)
							{
								goto IL_0519;
							}
							text = masterBondsHonor.pronunciation;
						}
						else
						{
							global::Sekai.MasterHonor masterHonor = instance.GetMasterHonor(resourceId);
							global::Sekai.MasterHonorGroup masterHonorGroup = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterHonorGroup(masterHonor.groupId);
							if (masterHonorGroup == null)
							{
								goto IL_0519;
							}
							text = masterHonorGroup.pronunciation;
						}
						goto IL_0524;
					}
					case ContentListType.RecordJacket:
					{
						global::Sekai.Mysekai.MysekaiMusicRecordModel mysekaiMusicRecordModel;
						try
						{
							mysekaiMusicRecordModel = new global::Sekai.Mysekai.MysekaiMusicRecordModel(sort.resourceId);
						}
						catch (global::System.Exception exception)
						{
							global::CP.LogUtility.LogException(exception);
							return string.Empty;
						}
						if (mysekaiMusicRecordModel == null)
						{
							goto IL_0519;
						}
						text = mysekaiMusicRecordModel.Pronunciation;
						goto IL_0524;
					}
					case ContentListType.Penlight:
					{
						global::Sekai.MasterPenlight masterPenlight = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterPenlight(sort.resourceId);
						if (masterPenlight == null)
						{
							goto IL_0519;
						}
						text = masterPenlight.pronunciation;
						goto IL_0524;
					}
					case ContentListType.Collection:
					{
						global::Sekai.CustomProfile.MasterResource masterResource = (from keyValuePair in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileResourcesTable
							where keyValuePair.Key == Sekai.CustomProfile.ResourceType.collection
							select ImprovedLinq.FirstOrDefault(keyValuePair.Value, (global::Sekai.CustomProfile.MasterResource resource) =>
							{
								global::Sekai.UserResource userResource = sort;
								return resource.id == userResource.resourceId;
							})).FirstOrDefault();
						if (masterResource == null)
						{
							goto IL_0519;
						}
						text = masterResource.pronunciation;
						goto IL_0524;
					}
					case ContentListType.Tool:
					{
						global::Sekai.ApiData.MasterMysekaiTool mysekaiTool = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiTool(sort.resourceId);
						if (mysekaiTool == null)
						{
							goto IL_0519;
						}
						text = mysekaiTool.pronunciation;
						goto IL_0524;
					}
					case ContentListType.Item:
					{
						global::Sekai.ApiData.MasterMysekaiItem mysekaiItem = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiItem(sort.resourceId);
						if (mysekaiItem == null)
						{
							goto IL_0519;
						}
						text = mysekaiItem.pronunciation;
						goto IL_0524;
					}
					default:
					{
						global::Sekai.ApiData.MasterMysekaiMaterial masterMysekaiMaterial = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiMaterial(sort.resourceId);
						if (masterMysekaiMaterial == null)
						{
							goto IL_0519;
						}
						text = masterMysekaiMaterial.pronunciation;
						goto IL_0524;
					}
					case ContentListType.Road:
					case ContentListType.Fence:
					case ContentListType.Preset:
					case ContentListType.Member:
					case ContentListType.Photo:
					case ContentListType.AvatarFullSet:
					case ContentListType.AvatarCostume:
					case ContentListType.AvatarAccessory:
					case ContentListType.SiteEnvironment:
						break;
						IL_0519:
						text = null;
						goto IL_0524;
						IL_0524:
						return (text != null) ? text : "";
					}
				}
				global::CP.LogUtility.LogError($"{contentListType}は５０音順ソートが未実装");
			}
			return "";
		}

		private void OnInstantiate(global::Sekai.UI.ListViewItem item)
		{
		}

		protected new virtual void OnCreateCell(global::Sekai.UI.ListViewItem item, int listIndex)
		{
			UIPartsItemThumbnailListViewItem uIPartsItemThumbnailListViewItem = (UIPartsItemThumbnailListViewItem)item;
			SetupCell(listIndex, uIPartsItemThumbnailListViewItem, cellDataList[uIPartsItemThumbnailListViewItem.CurrentIndex]);
			uIPartsItemThumbnailListViewItem.SetClickSe("se_mysekai_ui_select");
			uIPartsItemThumbnailListViewItem.SetSelected(uIPartsItemThumbnailListViewItem.CurrentIndex == _selectIndex);
			base.OnCreateCell(uIPartsItemThumbnailListViewItem, listIndex);
		}

		private object GetSelectedCellData(int listIndex)
		{
			bool flag = cellDataList.IsNullOrEmpty();
			if ((uint)listIndex >> 31 << 31 == 0)
			{
				if (flag)
				{
					return null;
				}
				global::System.Collections.Generic.List<global::Sekai.UserResource> list = cellDataList;
				if (list.Count <= listIndex)
				{
					return null;
				}
				return list[listIndex];
			}
			return null;
		}

		private void SetupCell(int index, UIPartsItemThumbnailListViewItem cell, global::Sekai.UserResource userResource)
		{
			switch (_viewType)
			{
			case ViewType.Placeable:
				SetupCellInPlaceable(index, cell, userResource);
				break;
			default:
				SetupCellInDefault(index, cell, userResource);
				break;
			case ViewType.InPlaced:
				SetupCellInPlaced(index, cell, userResource);
				break;
			}
		}

		private void SetupCellInDefault(int index, UIPartsItemThumbnailListViewItem cell, global::Sekai.UserResource userResource)
		{
			Sekai.Constants.ResourceType resourceType = userResource.ResourceType;
			UIPartsItemThumbnailListViewItem uIPartsItemThumbnailListViewItem = cell;
			global::Sekai.UserResource userResource2 = userResource;
			if (resourceType == Sekai.Constants.ResourceType.custom_profile_collection_resource)
			{
				uIPartsItemThumbnailListViewItem.SetupCustomProfileCollectionResource(index, userResource2, (global::Sekai.UserResource _) =>
				{
					UIPartsItemThumbnailListViewItem uIPartsItemThumbnailListViewItem2 = cell;
					OnClickCell(userResource, uIPartsItemThumbnailListViewItem2.CurrentIndex);
				});
			}
			else
			{
				uIPartsItemThumbnailListViewItem.Setup(index, userResource2, (global::Sekai.UserResource _) =>
				{
					UIPartsItemThumbnailListViewItem uIPartsItemThumbnailListViewItem2 = cell;
					OnClickCell(userResource, uIPartsItemThumbnailListViewItem2.CurrentIndex);
				});
			}
		}

		private void SetupCellInPlaceable(int index, UIPartsItemThumbnailListViewItem cell, global::Sekai.UserResource userResource)
		{
			Sekai.Constants.ResourceType resourceType = userResource.ResourceType;
			if (resourceType == Sekai.Constants.ResourceType.custom_profile_collection_resource)
			{
				global::Sekai.UserResource userResource2 = userResource;
				global::Sekai.UserResource placeableUserResource = new global::Sekai.UserResource(userResource2.resourceId, userResource2.ResourceType, userResource.resourceLevel, global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance.GetCustomProfileCollectionResourcePlaceableCount(userResource.resourceId));
				cell.SetupCustomProfileCollectionResource(index, placeableUserResource, (global::Sekai.UserResource _) =>
				{
					UIPartsItemThumbnailListViewItem uIPartsItemThumbnailListViewItem = cell;
					OnClickCell(placeableUserResource, uIPartsItemThumbnailListViewItem.CurrentIndex);
				});
			}
			else
			{
				cell.Setup(index, userResource, (global::Sekai.UserResource _) =>
				{
					UIPartsItemThumbnailListViewItem uIPartsItemThumbnailListViewItem = cell;
					OnClickCell(userResource, uIPartsItemThumbnailListViewItem.CurrentIndex);
				});
			}
		}

		private void SetupCellInPlaced(int index, UIPartsItemThumbnailListViewItem cell, global::Sekai.UserResource userResource)
		{
			Sekai.Constants.ResourceType resourceType = userResource.ResourceType;
			if (resourceType == Sekai.Constants.ResourceType.custom_profile_collection_resource)
			{
				global::Sekai.UserResource userResource2 = userResource;
				global::Sekai.UserResource placedUserResource = new global::Sekai.UserResource(userResource2.resourceId, userResource2.ResourceType, userResource.resourceLevel, global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance.GetCustomProfileCollectionResourcePlacedCount(userResource.resourceId));
				cell.SetupCustomProfileCollectionResource(index, placedUserResource, (global::Sekai.UserResource _) =>
				{
					UIPartsItemThumbnailListViewItem uIPartsItemThumbnailListViewItem = cell;
					OnClickCell(placedUserResource, uIPartsItemThumbnailListViewItem.CurrentIndex);
				});
			}
			else
			{
				cell.Setup(index, userResource, (global::Sekai.UserResource _) =>
				{
					UIPartsItemThumbnailListViewItem uIPartsItemThumbnailListViewItem = cell;
					OnClickCell(userResource, uIPartsItemThumbnailListViewItem.CurrentIndex);
				});
			}
		}

		private void ResetListViewContentPosition()
		{
			listView.SetContentPosition(global::UnityEngine.Vector2.zero);
		}

		private bool HasCellDataList()
		{
			return cellDataList.Count < 1;
		}

		public override void OnClickCell(object obj, int index)
		{
			base.OnClickCell(obj, index);
			global::System.Collections.Generic.List<global::Sekai.UserResource> list = cellDataList;
			_selectIndex = index;
			if (list[index] != null)
			{
				_isCanRecycle?.Invoke(arg1: true, cellDataList[index].quantity);
			}
			else
			{
				global::CP.LogUtility.LogError("cell is null -> index : " + (int)index);
			}
		}

		private void SetNothingMessage()
		{
			bool active = HasCellDataList();
			_nothingText.gameObject.SetActive(active);
			_nothingText.enabled = active;
		}

		protected virtual void OnSelectCellTabList(global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData data)
		{
			if (selectTabCellData == null)
			{
				global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData viewData = data;
				if (viewData != null)
				{
					if (!(viewData is ContentTabViewData))
					{
						throw new global::System.InvalidCastException();
					}
					selectTabCellData = viewData as ContentTabViewData;
				}
				else
				{
					selectTabCellData = null;
				}
				ContentTabViewData contentTabViewData = viewData as ContentTabViewData;
			}
			global::System.Collections.Generic.List<global::Sekai.UserResource> list = cellDataList;
			if (list == null)
			{
				return;
			}
			if (selectTabCellData != null && list.Count >= 1)
			{
				global::Sekai.Mysekai.UserResourceSelectData userResourceSelectData = _backupSelectingUserResourceData.FirstOrDefault((global::Sekai.Mysekai.UserResourceSelectData userResourceSelectData3) =>
				{
					UserResourceContentList userResourceContentList = this;
					return userResourceSelectData3.Data == userResourceContentList.selectTabCellData;
				});
				global::System.Collections.Generic.List<global::Sekai.Mysekai.UserResourceSelectData> backupSelectingUserResourceData = _backupSelectingUserResourceData;
				global::UnityEngine.RectTransform content;
				if (userResourceSelectData != null)
				{
					bool flag = backupSelectingUserResourceData.Remove(userResourceSelectData);
					content = listView.ScrollRect.content;
					backupSelectingUserResourceData = _backupSelectingUserResourceData;
				}
				else
				{
					content = listView.ScrollRect.content;
				}
				backupSelectingUserResourceData.Add(new global::Sekai.Mysekai.UserResourceSelectData(selectTabCellData, _selectIndex, content.anchoredPosition));
			}
			ResetListViewContentPosition();
			global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData viewData2 = data;
			if (viewData2 != null)
			{
				if (!(viewData2 is ContentTabViewData))
				{
					throw new global::System.InvalidCastException();
				}
				selectTabCellData = viewData2 as ContentTabViewData;
				ContentTabViewData contentTabViewData2 = viewData2 as ContentTabViewData;
			}
			else
			{
				selectTabCellData = null;
			}
			ContentTabViewData contentTabViewData3 = viewData2 as ContentTabViewData;
			ContentListSortDropDown sortDropdown = _sortDropdown;
			_selectIndex = 0;
			UpdateCellDataList(sortDropdown.SortType, _sortDropdown.SortOrderBy);
			global::System.Collections.Generic.List<global::Sekai.UserResource> list2 = cellDataList;
			listView.CreateViewItem(list2.Count);
			global::Sekai.Mysekai.UserResourceSelectData userResourceSelectData2 = _backupSelectingUserResourceData.FirstOrDefault((global::Sekai.Mysekai.UserResourceSelectData userResourceSelectData3) => userResourceSelectData3.Data == data);
			if (userResourceSelectData2 != null)
			{
				float x = userResourceSelectData2.ScrollPosition.x;
				global::UnityEngine.Vector2 scrollPosition = userResourceSelectData2.ScrollPosition;
				float y = userResourceSelectData2.ScrollPosition.y;
				if (x != 0f || y != 0f)
				{
					listView.SetContentPosition(scrollPosition);
				}
				SetSelectedObjectAndIndex(cellDataList[userResourceSelectData2.Index], userResourceSelectData2.Index);
			}
			else
			{
				global::System.Collections.Generic.List<global::Sekai.UserResource> list3 = cellDataList;
				if (list3.Count >= 1)
				{
					SetSelectedObjectAndIndex(list3.First(), 0);
				}
			}
			global::System.Action<global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData, global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData> onSelectGenreTab = _onSelectGenreTab;
			if (onSelectGenreTab != null)
			{
				onSelectGenreTab(arg1: selectTabCellData, arg2: data);
			}
		}

		public void SelectUserResourceFirstItem()
		{
			global::Sekai.UI.ListView listView = base.listView;
			_selectIndex = 0;
			listView.SetContentFirstIndex(0, snapSkip: true);
		}

		public override void SetOnSortDropDown(global::System.Action sortDropDown)
		{
			_sortDropdown.SetDropDownAction(sortDropDown);
		}

		public override void SetOnSortOrder(global::System.Action action)
		{
			_sortDropdown.SetSortOrderAction(action);
		}

		public global::Sekai.Mysekai.UserResourceSelectData GetSelected(global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData next)
		{
			return _backupSelectingUserResourceData.FirstOrDefault((global::Sekai.Mysekai.UserResourceSelectData x) => x.Data == next);
		}

		public void SetOnSelectGenreTab(global::System.Action<global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData, global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData> onSelect)
		{
			_onSelectGenreTab = onSelect;
		}

		public void UpdateSelectIndex(int selectedIndex)
		{
			_selectIndex = selectedIndex;
		}
	}
}
