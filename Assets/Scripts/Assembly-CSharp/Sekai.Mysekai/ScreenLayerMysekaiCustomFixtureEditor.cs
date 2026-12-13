using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using Sekai.ApiData;
using Sekai.Constants;
using Sekai.CustomProfile;
using Sekai.Extensions;
using Sekai.Mysekai.Inventory;
using Sekai.Mysekai.Site;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class ScreenLayerMysekaiCustomFixtureEditor : global::Sekai.ScreenLayer
	{
		internal class CustomFixtureData
		{
			public readonly int CustomFixtureId;

			public readonly UIPartsFixtureThumbnail.FixtureThumbnailData ThumbnailData;

			public CustomFixtureData(int customFixtureId, UIPartsFixtureThumbnail.FixtureThumbnailData thumbnailData)
			{
				ThumbnailData = thumbnailData;
				CustomFixtureId = customFixtureId;
			}
		}

		[global::System.SerializableAttribute]
		[global::System.Runtime.CompilerServices.CompilerGeneratedAttribute]
		private sealed class _003C_003Ec
		{
			public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

			public static global::System.Func<global::Sekai.ApiData.MasterMysekaiFixture, bool> _003C_003E9__17_0;

			public static global::System.Comparison<global::Sekai.Mysekai.ScreenLayerMysekaiCustomFixtureEditor.CustomFixtureData> _003C_003E9__17_1;

			public static global::System.Comparison<global::Sekai.Mysekai.ScreenLayerMysekaiCustomFixtureEditor.CustomFixtureData> _003C_003E9__17_2;

			internal bool _003CCreateCustomFixtureDataList_003Eb__17_0(global::Sekai.ApiData.MasterMysekaiFixture x)
			{
				return global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.HasMysekaiBlueprint(x.id);
			}

			internal int _003CCreateCustomFixtureDataList_003Eb__17_1(CustomFixtureData a, CustomFixtureData b)
			{
				return a.CustomFixtureId.CompareTo(b.CustomFixtureId);
			}

			internal int _003CCreateCustomFixtureDataList_003Eb__17_2(CustomFixtureData a, CustomFixtureData b)
			{
				return b.CustomFixtureId.CompareTo(a.CustomFixtureId);
			}
		}

		private readonly string _displayIconName = "icon_custom_furniture";

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.ListView _listView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsSortOrder _sortOrderChanger;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _emptyBaseFixtureText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _customFixtureInfoText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _displayIcon;

		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.Inventory.CustomFixtureEditorPreview _inventoryPreview;

		private MysekaiCustomFixtureEditorBootData _bootArg;

		private readonly global::System.Collections.Generic.List<global::Sekai.Mysekai.ScreenLayerMysekaiCustomFixtureEditor.CustomFixtureData> _cellDataList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.ScreenLayerMysekaiCustomFixtureEditor.CustomFixtureData>();

		private CustomFixtureData _selectedCellData;

		private global::Sekai.SortOrderBy _currentSortOrderBy;

		private global::System.Threading.CancellationTokenSource _loadAssetBundleToken;

		private global::System.Threading.CancellationTokenSource _previewSetupCts;

		protected override void OnBoot(global::Sekai.ScreenLayer.BootArgBase bootArg)
		{
			if (bootArg != null)
			{
				_bootArg = bootArg as MysekaiCustomFixtureEditorBootData;
				MysekaiCustomFixtureEditorBootData mysekaiCustomFixtureEditorBootData = bootArg as MysekaiCustomFixtureEditorBootData;
			}
			else
			{
				_bootArg = null;
			}
			base.OnBoot(bootArg);
		}

		protected override void OnInitComponent()
		{
			Setup().Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask Setup()
		{
			_listView.OnCreateCell = OnCreateCell;
			RefreshCustomFixtureDataList();
			_sortOrderChanger.Setup(_currentSortOrderBy, OnChangeSortOrderBy);
			global::Sekai.ScreenManager.Instance.ShowBackground(global::Sekai.ScreenLayerBackground.BackgroundType.MysekaiCommon);
			global::Sekai.ScreenManager.Instance.OnBackUIScreenOverride = (bool _) =>
			{
				_bootArg?.OnClose?.Invoke();
			};
			await LoadAssetBundleAsync();
		}

		private global::System.Collections.Generic.IEnumerable<global::Sekai.Mysekai.ScreenLayerMysekaiCustomFixtureEditor.CustomFixtureData> CreateCustomFixtureDataList()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.ScreenLayerMysekaiCustomFixtureEditor.CustomFixtureData> list = new global::System.Collections.Generic.List<global::Sekai.Mysekai.ScreenLayerMysekaiCustomFixtureEditor.CustomFixtureData>();
			foreach (global::Sekai.ApiData.MasterMysekaiFixture item in from x in global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixtures()
				where global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.HasMysekaiBlueprint(x.id)
				select x)
			{
				CustomFixtureData customFixtureData = CreateCustomFixtureData(item);
				if (customFixtureData != null)
				{
					list.Add(customFixtureData);
				}
			}
			switch (_currentSortOrderBy)
			{
			case global::Sekai.SortOrderBy.Desc:
				list.Sort((CustomFixtureData a, CustomFixtureData b) => b.CustomFixtureId.CompareTo(a.CustomFixtureId));
				break;
			case global::Sekai.SortOrderBy.Asc:
			{
				list.Sort((CustomFixtureData a, CustomFixtureData b) => a.CustomFixtureId.CompareTo(b.CustomFixtureId));
				break;
			}
			}
			return list;
		}

		private CustomFixtureData CreateCustomFixtureData(global::Sekai.ApiData.MasterMysekaiFixture masterMysekaiFixture)
		{
			if (masterMysekaiFixture == null)
			{
				return null;
			}
			global::Sekai.ApiData.MasterMysekaiFixture masterFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterFixture(masterMysekaiFixture.id);
			if (masterFixture != null)
			{
				if (_bootArg.SettableLayoutType != masterFixture.SettableLayoutType)
				{
					return null;
				}
				global::Sekai.ApiData.UserMysekaiFixture userMysekaiFixture = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserMysekaiFixture(masterMysekaiFixture.id);
				int num = global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureSiteLayoutedManager>.Instance.GetFixturePlaceableCount(masterMysekaiFixture.id, userMysekaiFixture?.textureId ?? 1);
				global::Sekai.ApiData.MasterMysekaiCustomFixture[] masterCustomFixtureList = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCustomFixtureList(masterMysekaiFixture.id);
				int num2 = masterCustomFixtureList.Length;
				if (num2 < 1)
				{
					return null;
				}
				long num3 = 0L;
				uint num4 = (uint)num2;
				while (true)
				{
					if ((uint)num3 >= num4)
					{
						throw new global::System.IndexOutOfRangeException();
					}
					Sekai.Constants.ResourceType attachedResourceType = _bootArg.AttachedResourceType;
					global::Sekai.ApiData.MasterMysekaiCustomFixture masterMysekaiCustomFixture = masterCustomFixtureList[(nint)num3];
					if (attachedResourceType > Sekai.Constants.ResourceType.custom_profile_collection_resource)
					{
						if (attachedResourceType != Sekai.Constants.ResourceType.bonds_honor)
						{
							if (attachedResourceType != Sekai.Constants.ResourceType.mysekai_music_record)
							{
								if (attachedResourceType != Sekai.Constants.ResourceType.mysekai_photo)
								{
									return null;
								}
								if (masterMysekaiCustomFixture.MysekaiCustomFixtureOrnamentType == global::Sekai.MysekaiCustomFixtureOrnamentType.mysekai_photo)
								{
									goto IL_0475;
								}
							}
							else if (masterMysekaiCustomFixture.MysekaiCustomFixtureOrnamentType == global::Sekai.MysekaiCustomFixtureOrnamentType.mysekai_music_record)
							{
								goto IL_0475;
							}
						}
						else if (masterMysekaiCustomFixture.MysekaiCustomFixtureOrnamentType == global::Sekai.MysekaiCustomFixtureOrnamentType.bonds_honor)
						{
							goto IL_0475;
						}
					}
					else if (attachedResourceType != Sekai.Constants.ResourceType.honor)
					{
						if (attachedResourceType != Sekai.Constants.ResourceType.penlight)
						{
							if (attachedResourceType != Sekai.Constants.ResourceType.custom_profile_collection_resource)
							{
								return null;
							}
							if (masterMysekaiCustomFixture.MysekaiCustomFixtureOrnamentType == global::Sekai.MysekaiCustomFixtureOrnamentType.custom_profile_resource_collection)
							{
								global::Sekai.CustomProfile.MasterResource masterResource = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.CustomProfileResourcesTable[Sekai.CustomProfile.ResourceType.collection].FirstOrDefault((global::Sekai.CustomProfile.MasterResource x) =>
								{
									global::Sekai.UserResource attachedResource = _bootArg.AttachedResource;
									return x.id == attachedResource.resourceId;
								});
								if (masterMysekaiCustomFixture.CustomProfileResourceCollectionType == masterResource.CustomProfileResourceCollectionType)
								{
									goto IL_0475;
								}
							}
						}
						else if (masterMysekaiCustomFixture.MysekaiCustomFixtureOrnamentType == global::Sekai.MysekaiCustomFixtureOrnamentType.penlight)
						{
							goto IL_0475;
						}
					}
					else if (masterMysekaiCustomFixture.MysekaiCustomFixtureOrnamentType == global::Sekai.MysekaiCustomFixtureOrnamentType.honor)
					{
						goto IL_0475;
					}
					int num5 = masterCustomFixtureList.Length;
					if (num3 + 1L >= num5)
					{
						break;
					}
					num3++;
					num4 = (uint)num5;
					continue;
					IL_0475:
					bool flag = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.MysekaiMissionRequireData.IsMissionPutFixture(masterMysekaiFixture, global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSiteId());
					return new CustomFixtureData(thumbnailData: new UIPartsFixtureThumbnail.FixtureThumbnailData(masterMysekaiFixture.id, userMysekaiFixture?.textureId ?? 1, num, showsInPlacedLabel: false, num > 0 && flag), customFixtureId: masterMysekaiCustomFixture.id);
				}
				return null;
			}
			return null;
		}

		private async global::Cysharp.Threading.Tasks.UniTask LoadAssetBundleAsync()
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _loadAssetBundleToken);
			global::UnityEngine.Texture2D texture2D = await global::Sekai.AssetBundleUtility.LoadOrDownloadAsset_Old<global::UnityEngine.Texture2D>(global::Sekai.AssetBundleNames.GetMysekaiCategoryIconName(_displayIconName), _displayIconName);
			if (!(texture2D == null))
			{
				_displayIcon.texture = texture2D;
				global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _loadAssetBundleToken);
				return;
			}
			throw new global::System.ArgumentNullException("AssetBundle:mysekai/icon/category_icon/のロードに失敗しました。");
		}

		private void RefreshCustomFixtureDataList()
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.ScreenLayerMysekaiCustomFixtureEditor.CustomFixtureData> cellDataList = _cellDataList;
			int count = cellDataList.Count;
			cellDataList.Clear();
			_cellDataList.AddRange(CreateCustomFixtureDataList());
			_selectedCellData = _cellDataList.FirstOrDefault();
			global::System.Collections.Generic.List<global::Sekai.Mysekai.ScreenLayerMysekaiCustomFixtureEditor.CustomFixtureData> cellDataList2 = _cellDataList;
			_listView.CreateViewItem(cellDataList2.Count);
			global::System.Collections.Generic.List<global::Sekai.Mysekai.ScreenLayerMysekaiCustomFixtureEditor.CustomFixtureData> cellDataList3 = _cellDataList;
			_emptyBaseFixtureText.SetActive(!cellDataList3.Any());
			UpdateSelectContent(0);
			RefreshPreview();
		}

		private void OnChangeSortOrderBy(global::Sekai.SortOrderBy sortOrder)
		{
			_currentSortOrderBy = sortOrder;
			RefreshCustomFixtureDataList();
		}

		private void OnCreateCell(global::Sekai.UI.ListViewItem item, int listIndex)
		{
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
			global::Sekai.UI.FixtureSelectCell fixtureSelectCell = item as global::Sekai.UI.FixtureSelectCell;
			global::Sekai.UI.FixtureSelectCell fixtureSelectCell2 = cell;
			CustomFixtureData data = _cellDataList[fixtureSelectCell2.CurrentIndex];
			CustomFixtureData customFixtureData = data;
			cell.Setup(listIndex, customFixtureData.ThumbnailData, () =>
			{
				global::Sekai.UI.FixtureSelectCell fixtureSelectCell3 = cell;
				OnSelectCell(data, fixtureSelectCell3.CurrentIndex);
			});
		}

		private void OnSelectCell(CustomFixtureData cellData, int index)
		{
			_selectedCellData = cellData;
			RefreshPreview();
			UpdateSelectContent(index);
		}

		private void RefreshPreview()
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref _previewSetupCts);
			if (_selectedCellData != null)
			{
				global::Sekai.ApiData.MasterMysekaiCustomFixture masterCustomFixture = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterCustomFixture(_selectedCellData.CustomFixtureId);
				SetDisplayLabelText(masterCustomFixture);
				MysekaiCustomFixtureEditorBootData bootArg = _bootArg;
				object obj;
				switch (bootArg.AttachedResourceType)
				{
				case Sekai.Constants.ResourceType.mysekai_photo:
					obj = bootArg.AttachedPhotoData;
					break;
				case Sekai.Constants.ResourceType.mysekai_music_record:
					obj = bootArg.AttachedRecordModel;
					break;
				case Sekai.Constants.ResourceType.bonds_honor:
					obj = bootArg.AttachedBondsHonorData;
					bootArg = _bootArg;
					break;
				default:
					obj = bootArg.AttachedResource;
					break;
				case Sekai.Constants.ResourceType.honor:
					obj = bootArg.AttachedHonorData;
					break;
				}
				_inventoryPreview.Setup(obj, masterCustomFixture, bootArg.AttachedResourceType, OnSelectFixture, IsAllowedToSetup(), _previewSetupCts.Token).Forget();
			}
			else
			{
				_inventoryPreview.SetupEmpty();
			}
		}

		private bool IsAllowedToSetup()
		{
			return _selectedCellData.ThumbnailData.quantity > 0;
		}

		private void OnSelectFixture(FixtureSelectorEventData eventData)
		{
			_bootArg?.OnSelectFixture?.Invoke(eventData);
		}

		private void UpdateSelectContent(int selectIndex)
		{
			_listView.OnExcuteAllCell((global::Sekai.UI.ListViewItem x, int i) =>
			{
				if (x is not null && x is global::Sekai.UI.FixtureSelectCell)
				{
					(x as global::Sekai.UI.FixtureSelectCell).SetSelected(selectIndex == i);
				}
			});
		}

		private void SetDisplayLabelText(global::Sekai.ApiData.MasterMysekaiCustomFixture masterCustomFixture)
		{
			if (masterCustomFixture != null)
			{
				if (_customFixtureInfoText == null)
				{
					global::CP.LogUtility.LogError("masterCustomFixture or customFixtureInfoText is null.");
					return;
				}
				string value = global::Sekai.WordingManager.Get((masterCustomFixture.MysekaiCustomFixtureType != global::Sekai.MysekaiCustomFixtureType.photo_frame) ? "WORD_CUSTOM_GOODS_DISPLAY" : "WORD_CUSTOM_PHOTO_DISPLAY");
				_customFixtureInfoText.SetText(value);
			}
			else
			{
				global::CP.LogUtility.LogError("masterCustomFixture or customFixtureInfoText is null.");
			}
		}

		private void OnClose()
		{
			_bootArg?.OnClose?.Invoke();
		}

		protected override void OnScreenStart()
		{
		}

		protected override void OnFinishStartAnimation()
		{
		}

		public override void OnWillExit()
		{
			global::Sekai.ScreenManager.Instance.HideBackground();
			global::Sekai.ScreenManager.Instance.OnBackUIScreenOverride = null;
			ScreenWillExitDone();
		}

		protected override void OnExitStart()
		{
		}

		protected override void OnExited()
		{
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _loadAssetBundleToken);
			global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref _previewSetupCts);
			_inventoryPreview.Release();
		}

		protected override void OnExitScene()
		{
		}
	}
}
