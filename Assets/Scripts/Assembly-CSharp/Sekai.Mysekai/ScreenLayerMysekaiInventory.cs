using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Constants;
using Sekai.Mysekai.ContentList;
using Sekai.Mysekai.Inventory;
using Sekai.Mysekai.Site;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class ScreenLayerMysekaiInventory : global::Sekai.ScreenLayer
	{
		public class BootArg : global::Sekai.ScreenLayer.BootArgBase
		{
			public global::Sekai.ApiData.MasterMysekaiFixture Fixture { get; set; }
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.ContentList.InventoryContentListSelector _contentListSelector;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _chestLimitTextRoot;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _chestLimitText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _chestLimitNumerText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _chestLimitDenomText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.Inventory.InventoryPreview _inventoryPreview;

		private BootArg bootArg;

		private global::Sekai.Mysekai.ContentList.ContentListType selectedContent;

		private MysekaiFixtureFilteredData _fixtureFilteredData;

		private int _currentSelectedCellIndex;

		private object _currentSelectedObj;

		private static global::Sekai.Mysekai.ContentList.ContentListType[] ContentListTypes => new global::Sekai.Mysekai.ContentList.ContentListType[4]
		{
			global::Sekai.Mysekai.ContentList.ContentListType.Fixture,
			global::Sekai.Mysekai.ContentList.ContentListType.Material,
			global::Sekai.Mysekai.ContentList.ContentListType.Item,
			global::Sekai.Mysekai.ContentList.ContentListType.Tool
		};

		protected override void OnBoot(global::Sekai.ScreenLayer.BootArgBase bootArg)
		{
			if (bootArg != null)
			{
				this.bootArg = bootArg as BootArg;
				if (bootArg is BootArg)
				{
					BootArg bootArg2 = bootArg as BootArg;
				}
			}
			else
			{
				this.bootArg = null;
			}
			_fixtureFilteredData = MysekaiFixtureFilteredData.LoadFromStorage(MysekaiFixtureFilteredData.SearchTargetType.Inventory);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Register(MysekaiEventType.FixtureFilterSettingChanged, OnChangedFixtureFilterSetting);
			ExecuteHarvestLogData().Forget();
			MysekaiUtility.HideMysekaiMultiplayUI();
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
			_currentSelectedCellIndex = 0;
			_currentSelectedObj = null;
			_contentListSelector.Setup(ContentListTypes, SelectContent, isCalcColumnCount: false, () =>
			{
				SetupInventoryContent(null);
			});
			_contentListSelector.SetTabAction(OnSelectTab);
			_contentListSelector.SetSortOrderAction(OnSortOrder);
			_contentListSelector.SetSortDropDownAction(OnSortDropDown);
			_contentListSelector.SetOnSearch(OnSearch);
			_contentListSelector.SetTabClickSe("se_mysekai_ui_select");
			_contentListSelector.OnFixtureFilterChange = (bool isOn) =>
			{
				_contentListSelector.SelectFixtureFirstItem();
				global::Sekai.Mysekai.Inventory.InventoryPreview inventoryPreview = _inventoryPreview;
				if (inventoryPreview is null)
				{
					throw new global::System.NullReferenceException();
				}
				inventoryPreview.SetRecycleButtonEnable(!isOn);
			};
			_contentListSelector.CanRecycleAction = SetRecycleButton;
			_inventoryPreview.SetRecycleButtonAction(() =>
			{
				_inventoryPreview.Setup();
				_inventoryPreview.OpenDisassembleDialog().Forget();
			});
			_contentListSelector.OnSelectContentType = OnSelectContentType;
			_inventoryPreview.Setup(null, global::Sekai.Mysekai.ContentList.ContentListType.Fixture, null);
			UpdateLimitText(selectedContent = _contentListSelector.SelectList.contentListType);
			_contentListSelector.SelectFixtureFirstItem();
			_contentListSelector.SelectUserResourceFirstItem(global::Sekai.Mysekai.ContentList.ContentListType.Material);
			_contentListSelector.SelectUserResourceFirstItem(global::Sekai.Mysekai.ContentList.ContentListType.Item);
			_contentListSelector.SelectUserResourceFirstItem(global::Sekai.Mysekai.ContentList.ContentListType.Tool);
			
		}

		private void OnSelectTab(global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData prev, global::Sekai.UI.UIPartsLeftTabListCellBase.ViewData next)
		{
			global::Sekai.Mysekai.ContentList.ContentListBase selectList = _contentListSelector.SelectList;
			global::Sekai.Mysekai.ContentList.ContentListBase contentListBase;
			object obj;
			if (selectList is not null && selectList is FixtureInventoryContentList)
			{
				FixtureInventoryContentList fixtureInventoryContentList = selectList as FixtureInventoryContentList;
				if (((global::System.Collections.Generic.IReadOnlyCollection<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData>)fixtureInventoryContentList.CellDataList).Count == 0)
				{
					return;
				}
				FixtureInventoryFixtureSelectData selected = fixtureInventoryContentList.GetSelected(next);
				if (selected != null)
				{
					SelectContent(fixtureInventoryContentList, selected.Obj, selected.Index);
					fixtureInventoryContentList.UpdateSelectIndex(selected.Index);
					return;
				}
				UIPartsFixtureThumbnail.FixtureThumbnailData fixtureThumbnailData = ((global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData>)fixtureInventoryContentList.CellDataList)[0];
				contentListBase = fixtureInventoryContentList;
				obj = fixtureThumbnailData;
			}
			else
			{
				global::Sekai.Mysekai.ContentList.ContentListBase selectList2 = _contentListSelector.SelectList;
				if (selectList2 is null || !(selectList2 is global::Sekai.Mysekai.ContentList.UserResourceContentList) || !(selectList2 is global::Sekai.Mysekai.ContentList.UserResourceContentList userResourceContentList) || ((global::System.Collections.Generic.IReadOnlyCollection<global::Sekai.UserResource>)(global::System.Collections.Generic.List<global::Sekai.UserResource>)userResourceContentList.CellDataList).Count == 0)
				{
					return;
				}
				UserResourceSelectData selected2 = userResourceContentList.GetSelected(next);
				global::System.Collections.Generic.List<global::Sekai.UserResource> list = (global::System.Collections.Generic.List<global::Sekai.UserResource>)userResourceContentList.CellDataList;
				if (selected2 != null)
				{
					SelectContent(userResourceContentList, ((global::System.Collections.Generic.IReadOnlyList<global::Sekai.UserResource>)list)[selected2.Index], selected2.Index);
					userResourceContentList.UpdateSelectIndex(selected2.Index);
					return;
				}
				global::Sekai.UserResource userResource = ((global::System.Collections.Generic.IReadOnlyList<global::Sekai.UserResource>)list)[0];
				contentListBase = userResourceContentList;
				obj = userResource;
			}
			SelectContent(contentListBase, obj, 0);
		}

		private void OnSortOrder()
		{
			UpdateSelectContent();
		}

		private void OnSortDropDown()
		{
			UpdateSelectContent();
		}

		private void UpdateSelectContent()
		{
			global::Sekai.Mysekai.ContentList.ContentListBase selectList = _contentListSelector.SelectList;
			global::Sekai.Mysekai.ContentList.ContentListBase selectList2;
			object obj;
			if (selectList is not null && selectList is FixtureInventoryContentList)
			{
				FixtureInventoryContentList fixtureInventoryContentList = selectList as FixtureInventoryContentList;
				if (((global::System.Collections.Generic.IReadOnlyCollection<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData>)fixtureInventoryContentList.CellDataList).Count == 0)
				{
					return;
				}
				selectList2 = _contentListSelector.SelectList;
				obj = ((global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData>)(global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData>)fixtureInventoryContentList.CellDataList)[_currentSelectedCellIndex];
			}
			else
			{
				global::Sekai.Mysekai.ContentList.ContentListBase selectList3 = _contentListSelector.SelectList;
				if (selectList3 is null || !(selectList3 is global::Sekai.Mysekai.ContentList.UserResourceContentList))
				{
					return;
				}
				global::Sekai.Mysekai.ContentList.UserResourceContentList userResourceContentList = selectList3 as global::Sekai.Mysekai.ContentList.UserResourceContentList;
				if (((global::System.Collections.Generic.IReadOnlyCollection<global::Sekai.UserResource>)(global::System.Collections.Generic.List<global::Sekai.UserResource>)userResourceContentList.CellDataList).Count == 0)
				{
					return;
				}
				selectList2 = _contentListSelector.SelectList;
				obj = ((global::System.Collections.Generic.IReadOnlyList<global::Sekai.UserResource>)(global::System.Collections.Generic.List<global::Sekai.UserResource>)userResourceContentList.CellDataList)[_currentSelectedCellIndex];
			}
			SelectContent(selectList2, obj, _currentSelectedCellIndex);
		}

		private void OnSelectContentType(int contentType)
		{
			if (selectedContent == ContentListTypes[contentType])
			{
				return;
			}
			global::Sekai.Mysekai.ContentList.ContentListBase selectList = _contentListSelector.SelectList;
			global::Sekai.Mysekai.ContentList.InventoryContentListSelector contentListSelector = _contentListSelector;
			object selectedObject = selectList.SelectedObject;
			if (contentListSelector.SelectList is null)
			{
				throw new global::System.NullReferenceException();
			}
			global::Sekai.Mysekai.ContentList.ContentListType contentListType = ContentListTypes[contentType];
			global::Sekai.Mysekai.Inventory.InventoryPreview inventoryPreview = _inventoryPreview;
			selectedContent = contentListType;
			inventoryPreview.SetRecycleButtonState(contentListType != global::Sekai.Mysekai.ContentList.ContentListType.Item);
			_contentListSelector.SetFixtureFilterToggleActive(selectedContent == global::Sekai.Mysekai.ContentList.ContentListType.Fixture);
			UpdateLimitText(selectedContent);
			if (_contentListSelector.GetContentDataCount() != 0)
			{
				global::Sekai.Mysekai.ContentList.ContentListBase selectList2 = _contentListSelector.SelectList;
				if (selectedObject != null)
				{
					SelectContent(selectList2, selectedObject, _contentListSelector.SelectList.SelectedIndex);
					return;
				}
				global::Sekai.Mysekai.ContentList.ContentListType contentListType2 = selectList2.contentListType;
				if (contentListType2 == global::Sekai.Mysekai.ContentList.ContentListType.Fixture)
				{
					_contentListSelector.SelectFixtureFirstItem();
				}
				else if ((uint)(contentListType2 + -7) < 3u)
				{
					global::Sekai.Mysekai.ContentList.InventoryContentListSelector contentListSelector2 = _contentListSelector;
					contentListSelector2.SelectUserResourceFirstItem(contentListSelector2.SelectList.contentListType);
				}
			}
			else
			{
				_inventoryPreview.ShowEmpty();
			}
		}

		private void OnSearch()
		{
			MysekaiFixtureTagUtility.ShowMysekaiFixtureSearchDialog(ApplyFixtureFilter, isShowNotCreatedFilter: false, MysekaiFixtureFilteredData.SearchTargetType.Inventory);
		}

		private void ApplyFixtureFilter()
		{
			_fixtureFilteredData = MysekaiFixtureFilteredData.LoadFromStorage(MysekaiFixtureFilteredData.SearchTargetType.Inventory);
			_contentListSelector.UpdateView();
			_contentListSelector.SelectFixtureFirstItem();
		}

		private void OnChangedFixtureFilterSetting(MysekaiEventDataBase eventDataBase)
		{
			if (eventDataBase != null && eventDataBase is FixtureFilterSettingChangedEventData)
			{
				FixtureFilterSettingChangedEventData fixtureFilterSettingChangedEventData = eventDataBase as FixtureFilterSettingChangedEventData;
				ApplyFixtureFilter();
			}
		}

		private void UpdateLimitText(global::Sekai.Mysekai.ContentList.ContentListType contentListType)
		{
			// SekaiMS: everything is owned ×9999 with no chest limit, so the "所持 n/limit" line only overflowed.
			_chestLimitTextRoot.SetActive(value: false);
		}

		private global::UnityEngine.Color GetDenomTextColor(int have, int limit)
		{
			global::UnityEngine.Color wHITE_ALPHA_ = global::Sekai.ColorUtility.WHITE_ALPHA_1;
			global::UnityEngine.Color cOLOR_PINK = global::Sekai.ColorUtility.COLOR_PINK;
			return (have >= limit) ? cOLOR_PINK : wHITE_ALPHA_;
		}

		private void SetupInventoryContent(object obj)
		{
			_inventoryPreview.Setup(obj, selectedContent, OnDisassemble);
		}

		private void OnDisassemble(global::Sekai.SuiteUser updatedResources)
		{
			global::Sekai.Mysekai.ContentList.InventoryContentListSelector contentListSelector = _contentListSelector;
			object currentSelectedObj = _currentSelectedObj;
			global::Sekai.Mysekai.ContentList.ContentListBase selectList = contentListSelector.SelectList;
			global::UnityEngine.Vector2 contentPosition = selectList.ListView.GetContentPosition();
			object obj;
			if (selectList is FixtureInventoryContentList)
			{
				FixtureInventoryContentList fixtureInventoryContentList = selectList as FixtureInventoryContentList;
				_contentListSelector.UpdateCellDataListAll();
				_contentListSelector.UpdateListViewAll();
				obj = OnFixtureContentDisassemble(updatedResources, fixtureInventoryContentList, currentSelectedObj);
				SetFixtureRecycleButton(fixtureInventoryContentList);
			}
			else if (selectList is global::Sekai.Mysekai.ContentList.UserResourceContentList)
			{
				global::Sekai.Mysekai.ContentList.UserResourceContentList userResourceContentList = selectList as global::Sekai.Mysekai.ContentList.UserResourceContentList;
				_contentListSelector.UpdateCellDataListAll();
				_contentListSelector.UpdateListViewAll();
				obj = UserResourceContentDisassemble(updatedResources, userResourceContentList, currentSelectedObj);
				SetUserResourceRecycleButton();
			}
			else
			{
				obj = null;
			}
			UpdateLimitText(selectedContent);
			SelectContent(_contentListSelector.SelectList, obj, _currentSelectedCellIndex);
			selectList.ListView.SetContentPosition(contentPosition);
			selectList.SetSelectedObjectAndIndex(obj, _currentSelectedCellIndex);
			if (global::Sekai.Mysekai.Site.SiteManager.IsExistInstance)
			{
				ISiteController currentSite = global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSite();
				if (currentSite != null && currentSite is HarvestSiteController)
				{
					RefreshBulkHarvestAvailabilityEventData eventData = new RefreshBulkHarvestAvailabilityEventData(((HarvestSiteModel)(currentSite as HarvestSiteController).SiteModel).SiteId);
					global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.RefreshBulkHarvestAvailability, eventData);
				}
			}
		}

		private object OnFixtureContentDisassemble(global::Sekai.SuiteUser updatedResources, FixtureInventoryContentList fixtureInventoryContentList, object disassembleObj)
		{
			UIPartsFixtureThumbnail.FixtureThumbnailData targetFixtureThumbnailData;
			if (disassembleObj != null)
			{
				if (!(disassembleObj is UIPartsFixtureThumbnail.FixtureThumbnailData))
				{
					throw new global::System.InvalidCastException();
				}
				targetFixtureThumbnailData = disassembleObj as UIPartsFixtureThumbnail.FixtureThumbnailData;
			}
			else
			{
				targetFixtureThumbnailData = null;
			}
			UIPartsFixtureThumbnail.FixtureThumbnailData fixtureThumbnailData = disassembleObj as UIPartsFixtureThumbnail.FixtureThumbnailData;
			if (fixtureInventoryContentList is not null)
			{
				global::Sekai.ApiData.UserMysekaiFixture userMysekaiFixture = updatedResources.userMysekaiFixtures.First((global::Sekai.ApiData.UserMysekaiFixture userMysekaiFixture2) =>
				{
					UIPartsFixtureThumbnail.FixtureThumbnailData fixtureThumbnailData2 = targetFixtureThumbnailData;
					global::Sekai.ApiData.MasterMysekaiFixture masterFixture = fixtureThumbnailData2.MasterFixture;
					return userMysekaiFixture2.mysekaiFixtureId == masterFixture.id && userMysekaiFixture2.textureId == fixtureThumbnailData2.TextureId;
				});
				if (((global::Sekai.Mysekai.ContentList.IContentList<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData>)fixtureInventoryContentList).CellDataList.Count > 0)
				{
					if (userMysekaiFixture.quantity == 0)
					{
						if (((global::Sekai.Mysekai.ContentList.IContentList<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData>)fixtureInventoryContentList).CellDataList.Count == 1)
						{
							_currentSelectedCellIndex = 0;
						}
						else
						{
							if (_currentSelectedCellIndex < ((global::Sekai.Mysekai.ContentList.IContentList<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData>)fixtureInventoryContentList).CellDataList.Count)
							{
								return ((global::Sekai.Mysekai.ContentList.IContentList<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData>)fixtureInventoryContentList).CellDataList[_currentSelectedCellIndex];
							}
							_currentSelectedCellIndex = ((global::Sekai.Mysekai.ContentList.IContentList<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData>)fixtureInventoryContentList).CellDataList.Count + -1;
						}
					}
					return ((global::Sekai.Mysekai.ContentList.IContentList<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData>)fixtureInventoryContentList).CellDataList[_currentSelectedCellIndex];
				}
				global::System.Collections.Generic.IReadOnlyList<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> cellDataList = ((global::Sekai.Mysekai.ContentList.IContentList<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData>)fixtureInventoryContentList).CellDataList;
				object currentSelectedObj = _currentSelectedObj;
				if (!cellDataList.Contains((currentSelectedObj == null) ? null : (currentSelectedObj as UIPartsFixtureThumbnail.FixtureThumbnailData)))
				{
					_contentListSelector.SelectFixtureFirstItem();
				}
				_currentSelectedCellIndex = 0;
			}
			else
			{
				global::CP.LogUtility.LogError("ContentListがIContentListを実装していませんでした. エンジニアまでお問い合わせください");
			}
			return null;
		}

		private void SetFixtureRecycleButton(FixtureInventoryContentList fixtureInventoryContentList)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData> list = (global::System.Collections.Generic.List<global::Sekai.Mysekai.UIPartsFixtureThumbnail.FixtureThumbnailData>)_contentListSelector.GetCellDataList();
			int count = list.Count;
			bool canDisassembled;
			bool buttonEnabled;
			if (count != 0)
			{
				int currentSelectedCellIndex = _currentSelectedCellIndex;
				if ((uint)currentSelectedCellIndex >> 31 << 31 != 0)
				{
					canDisassembled = false;
					buttonEnabled = false;
				}
				else if (currentSelectedCellIndex >= count)
				{
					canDisassembled = false;
					buttonEnabled = false;
				}
				else
				{
					global::Sekai.ApiData.MasterMysekaiFixture masterFixture = list[currentSelectedCellIndex].MasterFixture;
					int currentSelectedCellIndex2 = _currentSelectedCellIndex;
					bool isDisassembled = masterFixture.isDisassembled;
					int quantity = list[currentSelectedCellIndex2].quantity;
					FixtureInventoryContentList.ViewType putViewType = fixtureInventoryContentList.PutViewType;
					bool flag = isDisassembled;
					buttonEnabled = quantity > 0 && putViewType != FixtureInventoryContentList.ViewType.InPlaced;
					canDisassembled = flag;
				}
			}
			else
			{
				canDisassembled = false;
				buttonEnabled = false;
			}
			SetRecycleButton(canDisassembled, buttonEnabled);
		}

		private object UserResourceContentDisassemble(global::Sekai.SuiteUser suiteUser, global::Sekai.Mysekai.ContentList.UserResourceContentList userResourceContentList, object disassembleObj)
		{
			if (userResourceContentList is not null)
			{
				global::Sekai.UserResource userResource;
				if (disassembleObj != null)
				{
					if (!(disassembleObj is global::Sekai.UserResource))
					{
						throw new global::System.InvalidCastException();
					}
					userResource = disassembleObj as global::Sekai.UserResource;
				}
				else
				{
					userResource = null;
				}
				global::Sekai.UserResource userResource2 = disassembleObj as global::Sekai.UserResource;
				int num;
				switch (userResource.ResourceType)
				{
				default:
					num = 0;
					break;
				case global::Sekai.Constants.ResourceType.mysekai_tool:
					num = suiteUser.userMysekaiTools.FirstOrDefault((global::Sekai.ApiData.UserMysekaiTool x) =>
					{
						global::Sekai.UserResource userResource3 = userResource;
						return x.mysekaiToolId == userResource3.resourceId;
					}).quantity;
					break;
				case global::Sekai.Constants.ResourceType.mysekai_item:
					global::CP.LogUtility.LogError("アイテムはリサイクルできません");
					num = 0;
					break;
				case global::Sekai.Constants.ResourceType.mysekai_material:
					num = suiteUser.userMysekaiMaterials.FirstOrDefault((global::Sekai.ApiData.UserMysekaiMaterial x) =>
					{
						global::Sekai.UserResource userResource3 = userResource;
						return x.mysekaiMaterialId == userResource3.resourceId;
					}).quantity;
					break;
				}
				if (((global::Sekai.Mysekai.ContentList.IContentList<global::Sekai.UserResource>)userResourceContentList).CellDataList.Count > 0)
				{
					if (num == 0)
					{
						if (((global::Sekai.Mysekai.ContentList.IContentList<global::Sekai.UserResource>)userResourceContentList).CellDataList.Count == 1)
						{
							_currentSelectedCellIndex = 0;
						}
						else
						{
							if (_currentSelectedCellIndex < ((global::Sekai.Mysekai.ContentList.IContentList<global::Sekai.UserResource>)userResourceContentList).CellDataList.Count)
							{
								return ((global::Sekai.Mysekai.ContentList.IContentList<global::Sekai.UserResource>)userResourceContentList).CellDataList[_currentSelectedCellIndex];
							}
							_currentSelectedCellIndex = ((global::Sekai.Mysekai.ContentList.IContentList<global::Sekai.UserResource>)userResourceContentList).CellDataList.Count + -1;
						}
					}
					return ((global::Sekai.Mysekai.ContentList.IContentList<global::Sekai.UserResource>)userResourceContentList).CellDataList[_currentSelectedCellIndex];
				}
				global::System.Collections.Generic.IReadOnlyList<global::Sekai.UserResource> cellDataList = ((global::Sekai.Mysekai.ContentList.IContentList<global::Sekai.UserResource>)userResourceContentList).CellDataList;
				object currentSelectedObj = _currentSelectedObj;
				if (!cellDataList.Contains((currentSelectedObj == null) ? null : (currentSelectedObj as global::Sekai.UserResource)))
				{
					_contentListSelector.SelectUserResourceFirstItem(userResourceContentList.contentListType);
				}
				_currentSelectedCellIndex = 0;
			}
			else
			{
				global::CP.LogUtility.LogError("ContentListがIContentListを実装していませんでした. エンジニアまでお問い合わせください");
			}
			return null;
		}

		private void SetUserResourceRecycleButton()
		{
			global::System.Collections.Generic.List<global::Sekai.UserResource> list = (global::System.Collections.Generic.List<global::Sekai.UserResource>)_contentListSelector.GetCellDataList();
			bool buttonEnabled;
			bool canDisassembled;
			if (list.Count != 0)
			{
				int quantity = list[_currentSelectedCellIndex].quantity;
				buttonEnabled = quantity > 0;
				canDisassembled = true;
			}
			else
			{
				canDisassembled = false;
				buttonEnabled = false;
			}
			SetRecycleButton(canDisassembled, buttonEnabled);
		}

		private void SetRecycleButton(bool canDisassembled, bool buttonEnabled)
		{
			_inventoryPreview.SetRecycleButtonState(canDisassembled);
			_inventoryPreview.SetRecycleButtonEnable(buttonEnabled);
		}

		private void SelectContent(global::Sekai.Mysekai.ContentList.ContentListBase contentListBase, object obj, int selectIndex)
		{
			if (contentListBase != _contentListSelector.SelectList)
			{
				return;
			}
			_currentSelectedCellIndex = selectIndex;
			_currentSelectedObj = obj;
			SetupInventoryContent(obj);
			_contentListSelector.SelectList.OnExcuteAllCell((global::Sekai.UI.ListViewItem listViewItem, int _) =>
			{
				this.UpdateSelectContent(listViewItem, selectIndex);
			});
			global::Sekai.Mysekai.ContentList.ContentListType contentListType = contentListBase.contentListType;
			if (contentListType == global::Sekai.Mysekai.ContentList.ContentListType.Fixture)
			{
				if (!(contentListBase is FixtureInventoryContentList))
				{
					throw new global::System.InvalidCastException();
				}
				SetFixtureRecycleButton(contentListBase as FixtureInventoryContentList);
			}
			else if ((uint)(contentListType + -7) < 3u)
			{
				SetUserResourceRecycleButton();
			}
		}

		private void UpdateSelectContent(global::Sekai.UI.ListViewItem cell, int selectIndex)
		{
			if (cell is not null)
			{
				if (cell is global::Sekai.UI.FixtureSelectCell)
				{
					global::Sekai.UI.FixtureSelectCell fixtureSelectCell = cell as global::Sekai.UI.FixtureSelectCell;
					fixtureSelectCell.SetSelected(fixtureSelectCell.Index == selectIndex);
				}
				else if (cell is global::Sekai.Mysekai.ContentList.UIPartsItemThumbnailListViewItem)
				{
					global::Sekai.Mysekai.ContentList.UIPartsItemThumbnailListViewItem uIPartsItemThumbnailListViewItem = cell as global::Sekai.Mysekai.ContentList.UIPartsItemThumbnailListViewItem;
					uIPartsItemThumbnailListViewItem.SetSelected(uIPartsItemThumbnailListViewItem.Index == selectIndex);
				}
			}
		}

		protected override void OnScreenStart()
		{
		}

		protected override void OnFinishStartAnimation()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_enter_chest");
		}

		public override void OnWillExit()
		{
			MysekaiUtility.ShowMysekaiMultiplayUI();
			ScreenWillExitDone();
		}

		protected override void OnExitStart()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.SoundManager>.Instance.PlaySEOneShot("se_enter_chest_close");
		}

		protected override void OnExited()
		{
			_inventoryPreview.Release();
			MysekaiFixtureFilteredData.SaveToStorage(_fixtureFilteredData, MysekaiFixtureFilteredData.SearchTargetType.Inventory);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Remove(MysekaiEventType.FixtureFilterSettingChanged, OnChangedFixtureFilterSetting);
			_contentListSelector.Dispose();
		}

		protected override void OnExitScene()
		{
		}
	}
}
