using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Extensions;
using Sekai.Mysekai.Site;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai.ContentList
{
	public sealed class SiteEditFixtureContentListView : SiteEditContentListViewBase
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsFilterButton _searchButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsHashTagFilteredBalloon _hashTagFilteredBalloon;

		private ContentListType _contentListType;

		private readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> _cellDataList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData>();

		private global::Sekai.Mysekai.MysekaiFixtureFilteredData _fixtureFilteredData;

		private ContentTabViewData _selectedTabCellData;

		private global::System.Action<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData, int> _onSelectCell;

		public global::Sekai.UIPartsFilterButton SearchButton => _searchButton;

		public void Initialize(ContentListType contentListType, global::System.Action<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData, int> onSelectCell)
		{
			_contentListType = contentListType;
			_onSelectCell = onSelectCell;
			_sortDropdown.Initialize(contentListType, UpdateCellDataList, new SortType[5]
			{
				SortType.Get,
				SortType.Sequence,
				SortType.Count,
				SortType.AlphabeticalOrder,
				SortType.LayoutCost
			});
			InitializeListView();
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(global::Sekai.Mysekai.MysekaiEventType.UpdateFixtureCount, OnCellNotFound);
		}

		public void SetTabCellData(ContentTabViewData contentTabViewData)
		{
			_selectedTabCellData = contentTabViewData;
		}

		public override void UpdateView()
		{
			UpdateCellDataList(_sortDropdown.SortType, _sortDropdown.SortOrderBy);
			global::Sekai.Mysekai.MysekaiFixtureFilteredData fixtureFilteredData = _fixtureFilteredData;
			_searchButton.Filter = fixtureFilteredData.IsFiltered;
			SetupTagFilteredBalloon();
		}

		private void SetupTagFilteredBalloon()
		{
			if (!global::CP.GameObjectUtility.IsNull(_hashTagFilteredBalloon))
			{
				bool isFilteredTag = _fixtureFilteredData.IsFilteredTag;
				global::Sekai.UI.UIPartsHashTagFilteredBalloon hashTagFilteredBalloon = _hashTagFilteredBalloon;
				if (isFilteredTag)
				{
					hashTagFilteredBalloon.Setup(_fixtureFilteredData.TagIds);
					_hashTagFilteredBalloon.PlayAsync().Forget();
				}
				else
				{
					hashTagFilteredBalloon.Hide();
				}
			}
		}

		protected override void InitializeListView()
		{
			_listView.OnInstantiate = OnInstantiate;
			_listView.OnCreateCell = OnCreateCell;
			base.InitializeListView();
		}

		private void CreateCellDataList()
		{
			global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> collection = ConvertUserCanvasesToThumbnailData().Concat(ConvertUserFixturesToThumbnailData());
			global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> cellDataList = _cellDataList;
			int count = cellDataList.Count;
			cellDataList.Clear();
			if (count > 0)
			{
				cellDataList = _cellDataList;
			}
			cellDataList.AddRange(collection);
		}

		private void UpdateFixtureFilteredData()
		{
			_fixtureFilteredData = global::Sekai.Mysekai.MysekaiFixtureFilteredData.LoadFromStorage(global::Sekai.Mysekai.MysekaiFixtureFilteredData.SearchTargetType.SiteEdit);
		}

		private global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> ConvertUserFixturesToThumbnailData()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData>();
			global::Sekai.ApiData.UserMysekaiFixture[] userMysekaiFixtures = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiFixtures;
			if (userMysekaiFixtures.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					global::Sekai.ApiData.UserMysekaiFixture userMysekaiFixture = userMysekaiFixtures[(nint)num];
					if (TryConvertUserFixturesToThumbnailData(userMysekaiFixture, out var data))
					{
						int fixturePlaceableCount = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance.GetFixturePlaceableCount(userMysekaiFixture.mysekaiFixtureId, userMysekaiFixture.textureId);
						bool flag = global::Sekai.Mysekai.MysekaiFixtureUtility.IsSelectableFixture(userMysekaiFixture.mysekaiFixtureId);
						if (fixturePlaceableCount > 0 || flag)
						{
							list.Add(data);
						}
					}
					if (num + 1L >= userMysekaiFixtures.Length)
					{
						break;
					}
					num++;
				}
				return list;
			}
			return list;
		}

		private static bool TryConvertUserFixturesToThumbnailData(global::Sekai.ApiData.UserMysekaiFixture fixture, out global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData data)
		{
			if (fixture != null)
			{
				global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(fixture.mysekaiFixtureId);
				if (masterFixture == null)
				{
					data = null;
					return false;
				}
				if (global::Sekai.Mysekai.MysekaiFixtureUtility.IsCustomFixture(fixture.mysekaiFixtureId))
				{
					data = null;
					return false;
				}
				int fixturePlaceableCount = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance.GetFixturePlaceableCount(fixture.mysekaiFixtureId, fixture.textureId);
				if ((uint)fixturePlaceableCount >> 31 << 31 != 0)
				{
					data = null;
					return false;
				}
				data = new global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData(isMission: global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MysekaiMissionRequireData.IsMissionPutFixture(masterFixture, global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSiteId()), fixtureId: fixture.mysekaiFixtureId, textureId: fixture.textureId, quantity: fixturePlaceableCount);
				return true;
			}
			data = null;
			return false;
		}

		private global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> ConvertUserCanvasesToThumbnailData()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData>();
			global::Sekai.ApiData.UserMysekaiCanvas[] userMysekaiCanvases = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiCanvases;
			if (userMysekaiCanvases.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					if (TryConvertUserCanvasToThumbnailData(userMysekaiCanvases[(nint)num], out var data))
					{
						list.Add(data);
					}
					if (num + 1L >= userMysekaiCanvases.Length)
					{
						break;
					}
					num++;
				}
				return list;
			}
			return list;
		}

		private bool TryConvertUserCanvasToThumbnailData(global::Sekai.ApiData.UserMysekaiCanvas canvas, out global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData data)
		{
			if (canvas != null)
			{
				int num = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance.GetCanvasPlaceableCount(canvas.mysekaiFixtureId, canvas.cardId, canvas.isSpecialTraining);
				if ((uint)num >> 31 << 31 != 0)
				{
					data = null;
					return false;
				}
				data = new global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData(isMission: global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MysekaiMissionRequireData.IsMissionPutFixture(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(canvas.mysekaiFixtureId), global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSiteId()), fixtureId: canvas.mysekaiFixtureId, cardId: canvas.cardId, isSpecialTraining: canvas.isSpecialTraining, quantity: num);
				return true;
			}
			data = null;
			return false;
		}

		private void UpdateCellDataList(SortType sortType, global::Sekai.SortOrderBy sortOrder)
		{
			CreateCellDataList();
			_fixtureFilteredData = global::Sekai.Mysekai.MysekaiFixtureFilteredData.LoadFromStorage(global::Sekai.Mysekai.MysekaiFixtureFilteredData.SearchTargetType.SiteEdit);
			global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> collection = SortCellDataList(GetFilteredCellDataList(_cellDataList), sortType, sortOrder);
			global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> cellDataList = _cellDataList;
			int count = cellDataList.Count;
			cellDataList.Clear();
			if (count > 0)
			{
				cellDataList = _cellDataList;
			}
			cellDataList.AddRange(collection);
			global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> cellDataList2 = _cellDataList;
			_listView.CreateViewItem(cellDataList2.Count, isSnap: false);
			ResetListViewContentPosition();
			SetNothingMessage();
		}

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> GetFilteredCellDataList(global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> cellDataList)
		{
			return cellDataList.Where(IsValidFilter).ToList();
		}

		private bool IsValidFilter(global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData thumbnailData)
		{
			if (thumbnailData != null)
			{
				global::Sekai.ApiData.MasterMysekaiFixture masterFixture = thumbnailData.MasterFixture;
				if (masterFixture == null)
				{
					return false;
				}
				if (thumbnailData.quantity <= 0)
				{
					if (!global::Sekai.Mysekai.MysekaiFixtureUtility.IsHomeFixture(masterFixture))
					{
						return false;
					}
					int fixtureId = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetHomeFixture().FixtureId;
					masterFixture = thumbnailData.MasterFixture;
					if (fixtureId != masterFixture.id)
					{
						return false;
					}
				}
				if (!global::Sekai.Mysekai.MysekaiFixtureUtility.IsFiltered(masterFixture, _fixtureFilteredData))
				{
					return false;
				}
				if (!IsFilteredByContentListType(thumbnailData))
				{
					return false;
				}
				return IsFilteredByGenreSelection(thumbnailData);
			}
			return false;
		}

		private bool IsFilteredByGenreSelection(global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData thumbnailData)
		{
			ContentTabViewData selectedTabCellData = _selectedTabCellData;
			if (selectedTabCellData.IsSub)
			{
				return IsFilteredBySubGenreSelection(thumbnailData);
			}
			if (selectedTabCellData.ids.Any((int id) => id == 1))
			{
				return IsValidAllGenreFilter(thumbnailData.MysekaiFixtureMainGenreId);
			}
			return _selectedTabCellData.ids.Any((int id) => thumbnailData.MysekaiFixtureMainGenreId == id);
		}

		private bool IsFilteredBySubGenreSelection(global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData thumbnailData)
		{
			bool flag = _selectedTabCellData.ids.Any((int id) => id < 2);
			ContentTabViewData selectedTabCellData = _selectedTabCellData;
			if (flag)
			{
				return IsValidMainGenreFilter(selectedTabCellData.parentIds, thumbnailData.MysekaiFixtureMainGenreId);
			}
			return selectedTabCellData.ids.Any((int id) => thumbnailData.MysekaiFixtureSubGenreId == id);
		}

		private bool IsFilteredByContentListType(global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData thumbnailData)
		{
			if (thumbnailData != null)
			{
				global::Sekai.ApiData.MasterMysekaiFixture masterFixture = thumbnailData.MasterFixture;
				if (masterFixture == null)
				{
					return false;
				}
				if (global::Sekai.Mysekai.MysekaiFixtureUtility.IsGateFixture(masterFixture))
				{
					return false;
				}
				if (!global::Sekai.Mysekai.MysekaiFixtureUtility.IsCurrentFixtureMysekaiSettableSiteType(thumbnailData.MasterFixture, global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSite().SiteModel.SiteType))
				{
					return false;
				}
				global::Sekai.Mysekai.MysekaiFixturePlaceableFlags fixturePlaceableFlags = global::Sekai.Mysekai.MysekaiFixtureUtility.GetFixturePlaceableFlags(thumbnailData.MasterFixture);
				return _contentListType switch
				{
					ContentListType.OutDoor => (fixturePlaceableFlags & global::Sekai.Mysekai.MysekaiFixturePlaceableFlags.Outdoor) != 0, 
					ContentListType.Floor => (((uint)fixturePlaceableFlags >> 1) & 1) != 0, 
					ContentListType.Wall => (((uint)fixturePlaceableFlags >> 2) & 1) != 0, 
					_ => true, 
				};
			}
			return false;
		}

		private bool IsValidMainGenreFilter(global::System.Collections.Generic.List<int> selectedGenreIds, int mainGenreId)
		{
			return selectedGenreIds.Any((int x) =>
			{
				if (x == 1)
				{
					return this.IsValidAllGenreFilter(mainGenreId);
				}
				return mainGenreId == x;
			});
		}

		private bool IsValidAllGenreFilter(int mainGenreId)
		{
			global::Sekai.ApiData.MasterMysekaiFixtureMainGenre mysekaiFixtureMainGenre = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiFixtureMainGenre(mainGenreId);
			if (mysekaiFixtureMainGenre != null)
			{
				if ((uint)(mainGenreId + -7) < 2u)
				{
					return false;
				}
				if ((uint)mysekaiFixtureMainGenre.MainGenreType < 3u)
				{
					return false;
				}
				return mainGenreId != 11;
			}
			return false;
		}

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> SortCellDataList(global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> sortList, SortType sortType, global::Sekai.SortOrderBy sortOrder)
		{
			if ((uint)sortType <= 6u)
			{
				global::System.Linq.IOrderedEnumerable<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> source;
				global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> list;
				switch (sortType)
				{
				case SortType.LayoutCost:
					source = sortList.OrderBy(GetSortTypeLayoutCostOrderValue);
					goto IL_01b4;
				case SortType.AlphabeticalOrder:
					source = sortList.OrderBy((global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData sort) => sort.MasterFixture?.pronunciation);
					goto IL_01b4;
				case SortType.Count:
					source = sortList.OrderBy(GetSortTypeCountOrderValue);
					goto IL_01b4;
				case SortType.Get:
					source = sortList.OrderBy(GetSortTypeGetOrderValue);
					goto IL_01b4;
				default:
					source = sortList.OrderBy((global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData sort) =>
					{
						global::Sekai.ApiData.MasterMysekaiFixture masterFixture = sort.MasterFixture;
						int? num;
						if (masterFixture != null)
						{
							int seq = masterFixture.seq;
							num = null;
							num = seq;
						}
						else
						{
							num = null;
						}
						return num;
					});
					goto IL_01b4;
				case SortType.RarityOrder:
					break;
					IL_01b4:
					list = source.ToList();
					if (sortOrder != global::Sekai.SortOrderBy.Asc)
					{
						return global::System.Linq.Enumerable.Reverse(list).ToList();
					}
					return list;
				}
			}
			throw new global::System.ArgumentOutOfRangeException();
		}

		private long GetSortTypeGetOrderValue(global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData sort)
		{
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = sort.MasterFixture;
			global::Sekai.UserDataManager instance;
			if (masterFixture != null)
			{
				global::Sekai.MysekaiFixtureType fixtureType = masterFixture.FixtureType;
				instance = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
				if (fixtureType == global::Sekai.MysekaiFixtureType.canvas)
				{
					global::Sekai.ApiData.UserMysekaiCanvas userMysekaiCanvas = instance.UserMysekaiCanvases.FirstOrDefault((global::Sekai.ApiData.UserMysekaiCanvas v) =>
					{
						global::Sekai.ApiData.MasterMysekaiFixture masterFixture2 = sort.MasterFixture;
						int mysekaiFixtureId = v.mysekaiFixtureId;
						bool flag;
						int num;
						if (masterFixture2 == null)
						{
							flag = false;
							num = 0;
						}
						else
						{
							int id = masterFixture2.id;
							int? num2 = null;
							num2 = id;
							bool hasValue = num2.HasValue;
							num = num2.GetValueOrDefault();
							flag = hasValue;
						}
						return flag && mysekaiFixtureId == num;
					});
					if (userMysekaiCanvas == null)
					{
						return long.MaxValue;
					}
					return userMysekaiCanvas.lastObtainedAt;
				}
			}
			else
			{
				instance = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
			}
			global::Sekai.ApiData.UserMysekaiFixture userMysekaiFixture = instance.UserMysekaiFixtures.FirstOrDefault((global::Sekai.ApiData.UserMysekaiFixture v) =>
			{
				global::Sekai.ApiData.MasterMysekaiFixture masterFixture2 = sort.MasterFixture;
				int mysekaiFixtureId = v.mysekaiFixtureId;
				bool flag;
				int num;
				if (masterFixture2 == null)
				{
					flag = false;
					num = 0;
				}
				else
				{
					int id = masterFixture2.id;
					int? num2 = null;
					num2 = id;
					bool hasValue = num2.HasValue;
					num = num2.GetValueOrDefault();
					flag = hasValue;
				}
				return flag && mysekaiFixtureId == num;
			});
			if (userMysekaiFixture == null)
			{
				return long.MaxValue;
			}
			return userMysekaiFixture.lastObtainedAt;
		}

		private int GetSortTypeCountOrderValue(global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData sort)
		{
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = sort.MasterFixture;
			global::Sekai.UserDataManager instance;
			if (masterFixture != null)
			{
				global::Sekai.MysekaiFixtureType fixtureType = masterFixture.FixtureType;
				instance = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
				if (fixtureType == global::Sekai.MysekaiFixtureType.canvas)
				{
					global::Sekai.ApiData.UserMysekaiCanvas userMysekaiCanvas = instance.UserMysekaiCanvases.FirstOrDefault((global::Sekai.ApiData.UserMysekaiCanvas v) =>
					{
						global::Sekai.ApiData.MasterMysekaiFixture masterFixture2 = sort.MasterFixture;
						int mysekaiFixtureId = v.mysekaiFixtureId;
						bool flag;
						int num;
						if (masterFixture2 == null)
						{
							flag = false;
							num = 0;
						}
						else
						{
							int id = masterFixture2.id;
							int? num2 = null;
							num2 = id;
							bool hasValue = num2.HasValue;
							num = num2.GetValueOrDefault();
							flag = hasValue;
						}
						return flag && mysekaiFixtureId == num;
					});
					if (userMysekaiCanvas == null)
					{
						return int.MaxValue;
					}
					return userMysekaiCanvas.quantity;
				}
			}
			else
			{
				instance = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
			}
			global::Sekai.ApiData.UserMysekaiFixture userMysekaiFixture = instance.UserMysekaiFixtures.FirstOrDefault((global::Sekai.ApiData.UserMysekaiFixture v) =>
			{
				global::Sekai.ApiData.MasterMysekaiFixture masterFixture2 = sort.MasterFixture;
				int mysekaiFixtureId = v.mysekaiFixtureId;
				bool flag;
				int num;
				if (masterFixture2 == null)
				{
					flag = false;
					num = 0;
				}
				else
				{
					int id = masterFixture2.id;
					int? num2 = null;
					num2 = id;
					bool hasValue = num2.HasValue;
					num = num2.GetValueOrDefault();
					flag = hasValue;
				}
				return flag && mysekaiFixtureId == num;
			});
			if (userMysekaiFixture == null)
			{
				return int.MaxValue;
			}
			return userMysekaiFixture.quantity;
		}

		private int GetSortTypeLayoutCostOrderValue(global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData sort)
		{
			return sort.MasterFixture?.firstPutCost ?? 0;
		}

		private void OnInstantiate(global::Sekai.UI.ListViewItem item)
		{
		}

		private new void OnCreateCell(global::Sekai.UI.ListViewItem item, int listIndex)
		{
			if (_cellDataList.IsNullOrEmpty())
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> cellDataList = _cellDataList;
			int count = cellDataList.Count;
			int num = listIndex;
			if (count <= num)
			{
				return;
			}
			global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData fixtureThumbnailData = cellDataList[num];
			global::Sekai.UI.FixtureSelectCell cell;
			if (item is not null)
			{
				if (!(item is global::Sekai.UI.FixtureSelectCell))
				{
					throw new global::System.InvalidCastException();
				}
				cell = item as global::Sekai.UI.FixtureSelectCell;
			}
			else
			{
				cell = null;
			}
			global::Sekai.UI.FixtureSelectCell item2 = item as global::Sekai.UI.FixtureSelectCell;
			bool flag = global::Sekai.Mysekai.MysekaiFixtureUtility.IsHomeFixture(fixtureThumbnailData.MasterFixture);
			global::Sekai.UI.FixtureSelectCell fixtureSelectCell = cell;
			if (flag)
			{
				fixtureSelectCell.SetupHideInerText(fixtureThumbnailData, () =>
				{
					OnClickCell(listIndex);
				});
			}
			else
			{
				fixtureSelectCell.Setup(listIndex, fixtureThumbnailData, () =>
				{
					global::Sekai.UI.FixtureSelectCell fixtureSelectCell3 = cell;
					OnClickCell(fixtureSelectCell3.CurrentIndex);
				});
			}
			global::Sekai.UI.FixtureSelectCell fixtureSelectCell2 = cell;
			global::System.Action<global::Sekai.Mysekai.MysekaiEventDataBase> func = (global::Sekai.Mysekai.MysekaiEventDataBase dataBase) =>
			{
				UpdateCellDataEvent(cell, listIndex, dataBase);
			};
			global::Sekai.Mysekai.MysekaiEventAction mysekaiEventAction = default;
			fixtureSelectCell2.RemoveAllAndSetupEventDispatcher(new global::Sekai.Mysekai.MysekaiEventAction(global::Sekai.Mysekai.MysekaiEventType.UpdateFixtureCount, func));
			base.OnCreateCell(item2, listIndex);
		}

		private void OnCellNotFound(global::Sekai.Mysekai.MysekaiEventDataBase dataBase)
		{
			if (dataBase == null || !(dataBase is global::Sekai.Mysekai.UpdateFixtureEventData) || !(dataBase is global::Sekai.Mysekai.UpdateFixtureEventData { FixtureId: var fixtureId, TextureId: var textureId } updateFixtureEventData))
			{
				return;
			}
			int fixtureId2 = fixtureId;
			int textureId2 = textureId;
			int? cardId = updateFixtureEventData.CardId;
			bool? isSpecialTraining = updateFixtureEventData.IsSpecialTraining;
			if (_cellDataList.FirstOrDefault((global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData thumbnailData) =>
			{
				if (thumbnailData.MasterFixture.id == fixtureId2)
				{
					if (thumbnailData.TextureId != textureId2)
					{
						return false;
					}
					bool hasValue = ((int?)thumbnailData.cardId).HasValue;
					int valueOrDefault2 = ((int?)thumbnailData.cardId).GetValueOrDefault();
					bool hasValue2 = ((int?)cardId).HasValue;
					if (valueOrDefault2 != ((int?)cardId).GetValueOrDefault())
					{
						return false;
					}
					if (!(!hasValue ^ hasValue2))
					{
						return false;
					}
					bool? isSpecialTraining2 = thumbnailData.isSpecialTraining;
					bool? flag = isSpecialTraining;
					return (byte)(sbyte)((byte)(sbyte)((byte)(sbyte)((byte)((((uint)((isSpecialTraining2.HasValue ? 1 : 0) | (int)(((isSpecialTraining2 == true) ? 1u : 0u) << 8)) > 255u) ? 1 : 0) & 1) ^ (byte)((((uint)((flag.HasValue ? 1 : 0) | (int)(((flag == true) ? 1u : 0u) << 8)) > 255u) ? 1 : 0) & 1)) | (byte)(sbyte)((byte)((isSpecialTraining2.HasValue ? 1 : 0) & 1) ^ (byte)((flag.HasValue ? 1 : 0) & 1))) ^ (byte)1) != 0;
				}
				return false;
			}) != null)
			{
				return;
			}
			int valueOrDefault = ((int?)cardId).GetValueOrDefault();
			global::Sekai.UserDataManager instance = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance;
			global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData fixtureThumbnailData;
			if (valueOrDefault != 0)
			{
				global::Sekai.ApiData.UserMysekaiCanvas userMysekaiCanvas = instance.UserMysekaiCanvases.FirstOrDefault((global::Sekai.ApiData.UserMysekaiCanvas mysekaiCanvas) =>
				{
					if (mysekaiCanvas.mysekaiFixtureId == fixtureId2)
					{
						if (!((int?)cardId).HasValue)
						{
							return false;
						}
						if (mysekaiCanvas.cardId != ((int?)cardId).GetValueOrDefault())
						{
							return false;
						}
						bool? flag = isSpecialTraining;
						bool isSpecialTraining2Local2 = mysekaiCanvas.isSpecialTraining;
						return flag.HasValue && isSpecialTraining2Local2 == (uint)((flag.HasValue ? 1 : 0) | (int)(((flag == true) ? 1u : 0u) << 8)) > 255u;
					}
					return false;
				});
				if (userMysekaiCanvas == null || !TryConvertUserCanvasToThumbnailData(userMysekaiCanvas, out var data))
				{
					return;
				}
				fixtureThumbnailData = data;
			}
			else
			{
				global::Sekai.ApiData.UserMysekaiFixture userMysekaiFixture = instance.UserMysekaiFixtures.FirstOrDefault((global::Sekai.ApiData.UserMysekaiFixture mysekaiFixture) => mysekaiFixture.mysekaiFixtureId == fixtureId2 && mysekaiFixture.textureId == textureId2);
				if (userMysekaiFixture == null || !TryConvertUserFixturesToThumbnailData(userMysekaiFixture, out var data2))
				{
					return;
				}
				fixtureThumbnailData = data2;
			}
			if (fixtureThumbnailData != null && IsValidFilter(fixtureThumbnailData) && fixtureThumbnailData.quantity >= 1)
			{
				_cellDataList.Add(fixtureThumbnailData);
				global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> collection = SortCellDataList(_cellDataList, _sortDropdown.SortType, _sortDropdown.SortOrderBy);
				global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> cellDataList = _cellDataList;
				int count = cellDataList.Count;
				cellDataList.Clear();
				if (count > 0)
				{
					cellDataList = _cellDataList;
				}
				cellDataList.AddRange(collection);
				global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> cellDataList2 = _cellDataList;
				_listView.CreateViewItem(cellDataList2.Count, isSnap: false);
			}
		}

		private void UpdateCellDataEvent(global::Sekai.UI.FixtureSelectCell cell, int index, global::Sekai.Mysekai.MysekaiEventDataBase dataBase)
		{
			if (_cellDataList.IsNullOrEmpty())
			{
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> cellDataList = _cellDataList;
			int count = cellDataList.Count;
			int num = index;
			if (count <= num || dataBase == null || !(dataBase is global::Sekai.Mysekai.UpdateFixtureEventData) || !(dataBase is global::Sekai.Mysekai.UpdateFixtureEventData updateFixtureEventData))
			{
				return;
			}
			global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData fixtureThumbnailData = cellDataList[num];
			if (fixtureThumbnailData.MasterFixture.id != updateFixtureEventData.FixtureId || fixtureThumbnailData.TextureId != updateFixtureEventData.TextureId)
			{
				return;
			}
			bool hasValue = ((int?)fixtureThumbnailData.cardId).HasValue;
			int valueOrDefault = ((int?)fixtureThumbnailData.cardId).GetValueOrDefault();
			bool hasValue2 = updateFixtureEventData.CardId.HasValue;
			if (valueOrDefault != updateFixtureEventData.CardId.GetValueOrDefault() || !(!hasValue ^ hasValue2))
			{
				return;
			}
			bool? isSpecialTraining = fixtureThumbnailData.isSpecialTraining;
			bool? isSpecialTraining2 = updateFixtureEventData.IsSpecialTraining;
			if ((uint)((isSpecialTraining.HasValue ? 1 : 0) | (int)(((isSpecialTraining == true) ? 1u : 0u) << 8)) > 255u != (uint)((isSpecialTraining2.HasValue ? 1 : 0) | (int)(((isSpecialTraining2 == true) ? 1u : 0u) << 8)) > 255u || isSpecialTraining.HasValue != isSpecialTraining2.HasValue || !IsValidFilter(fixtureThumbnailData))
			{
				return;
			}
			global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData fixtureThumbnailData2 = RefreshCellData(fixtureThumbnailData);
			bool flag = global::Sekai.Mysekai.MysekaiFixtureUtility.IsHomeFixture(fixtureThumbnailData2.MasterFixture);
			global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> cellDataList2 = _cellDataList;
			if (flag)
			{
				cellDataList2[index] = fixtureThumbnailData2;
				cell.SetupHideInerText(fixtureThumbnailData2, () =>
				{
					OnClickCell(index);
				});
				cell.SetSelected(updateFixtureEventData.FixtureId, updateFixtureEventData.TextureId);
				return;
			}
			int quantity = fixtureThumbnailData2.quantity;
			int index2 = index;
			if (quantity > 0)
			{
				cellDataList2[index2] = fixtureThumbnailData2;
				cell.Setup(index, fixtureThumbnailData2, () =>
				{
					OnClickCell(index);
				});
			}
			else
			{
				cellDataList2.RemoveAt(index2);
				global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> cellDataList3 = _cellDataList;
				_listView.CreateViewItem(cellDataList3.Count, isSnap: false);
			}
		}

		private global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData RefreshCellData(global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData cellData)
		{
			if (cellData != null)
			{
				global::Sekai.ApiData.MasterMysekaiFixture masterFixture = cellData.MasterFixture;
				if (masterFixture == null)
				{
					return null;
				}
				if (masterFixture.FixtureType == global::Sekai.MysekaiFixtureType.canvas)
				{
					return RefreshCanvasCellData(cellData);
				}
				return RefreshFixtureCellData(cellData);
			}
			return null;
		}

		private global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData RefreshCanvasCellData(global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData cellData)
		{
			global::Sekai.ApiData.UserMysekaiCanvas userMysekaiCanvas = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiCanvases.FirstOrDefault((global::Sekai.ApiData.UserMysekaiCanvas v) =>
			{
				global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData fixtureThumbnailData = cellData;
				global::Sekai.ApiData.MasterMysekaiFixture masterFixture = fixtureThumbnailData.MasterFixture;
				if (v.mysekaiFixtureId == masterFixture.id)
				{
					if (!((int?)fixtureThumbnailData.cardId).HasValue)
					{
						return false;
					}
					if (v.cardId != ((int?)fixtureThumbnailData.cardId).GetValueOrDefault())
					{
						return false;
					}
					bool? isSpecialTraining = fixtureThumbnailData.isSpecialTraining;
					bool isSpecialTraining2 = v.isSpecialTraining;
					return isSpecialTraining.HasValue && isSpecialTraining2 == (uint)((isSpecialTraining.HasValue ? 1 : 0) | (int)(((isSpecialTraining == true) ? 1u : 0u) << 8)) > 255u;
				}
				return false;
			});
			if (userMysekaiCanvas == null)
			{
				return null;
			}
			global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData data;
			return (!TryConvertUserCanvasToThumbnailData(userMysekaiCanvas, out data)) ? null : data;
		}

		private global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData RefreshFixtureCellData(global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData cellData)
		{
			global::Sekai.ApiData.UserMysekaiFixture userMysekaiFixture = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiFixtures.FirstOrDefault((global::Sekai.ApiData.UserMysekaiFixture v) =>
			{
				global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData fixtureThumbnailData = cellData;
				global::Sekai.ApiData.MasterMysekaiFixture masterFixture = fixtureThumbnailData.MasterFixture;
				return v.mysekaiFixtureId == masterFixture.id && v.textureId == fixtureThumbnailData.TextureId;
			});
			if (userMysekaiFixture == null)
			{
				return null;
			}
			global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData data;
			return (!TryConvertUserFixturesToThumbnailData(userMysekaiFixture, out data)) ? null : data;
		}

		private void OnClickCell(int index)
		{
			global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData fixtureThumbnailData = _cellDataList[index];
			if (fixtureThumbnailData == null)
			{
				return;
			}
			if (global::Sekai.Mysekai.MysekaiFixtureUtility.IsHomeFixture(fixtureThumbnailData.MasterFixture))
			{
				global::Sekai.Mysekai.FixtureController homeFixture = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetHomeFixture();
				global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(homeFixture.FixtureId);
				if (masterFixture == null)
				{
					global::CP.LogUtility.LogError((global::CP.LogFilterType)0, $"家のマスターデータを取得しようとしましたが存在しませんでした, id:{homeFixture.FixtureId}");
					return;
				}
				if (fixtureThumbnailData.MasterFixture.id == homeFixture.FixtureId && fixtureThumbnailData.MasterFixture.colorCode != masterFixture.colorCode)
				{
					return;
				}
			}
			else if (fixtureThumbnailData.quantity < 1)
			{
				return;
			}
			_onSelectCell?.Invoke(fixtureThumbnailData, index);
		}

		protected override bool HasCellDataList()
		{
			return !_cellDataList.IsNullOrEmpty();
		}

		public override void Dispose()
		{
			SetOnCreateCell(null);
			global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> cellDataList = _cellDataList;
			int count = cellDataList.Count;
			cellDataList.Clear();
			_onSelectCell = null;
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(global::Sekai.Mysekai.MysekaiEventType.UpdateFixtureCount, OnCellNotFound);
		}

		public void SetOnSearch(global::System.Action onSearch)
		{
			_searchButton.SetCallback(onSearch);
		}
	}
}
