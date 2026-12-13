using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using CP;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using Sekai.ApiData;

using Sekai.Extensions;
using Sekai.Mysekai.Event;
using Sekai.Mysekai.Multi;
using Sekai.Mysekai.Site;
using Sekai.Scripts.UI.Dialog;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class ScreenLayerMysekaiPreset : global::Sekai.ScreenLayer
	{
		private const string MYSEKAI_PRESET_BUNDLE_NAME = "txt_preset_line";

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomRawImage _presetLogoImage;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _deletePresetButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _savePresetButton;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _applyPresetButton;

		[global::UnityEngine.SerializeField]
		private MysekaiPresetCell[] _presetCells;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _worldPassObject;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _worldPassObjectBtn;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _worldPassDescriptionObject;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _worldPassLimitTimeDeleteObject;

		private MysekaiPresetCell _selectedCell;

		private global::Sekai.AssetBundleLoader _assetBundleLoader;

		private SitePresetData _sitePresetData;

		private global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlotNameRequest> _presetSlotNameList = new global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlotNameRequest>();

		private int _currentPresetID;

		private global::System.Threading.CancellationTokenSource[] _loadImageCts;

		private void BootProcess(global::Sekai.ScreenLayer.BootArgBase bootArgBase)
		{
			LoadPresetLogoImage();
			ScreenBootDone();
		}

		protected override void OnBoot(global::Sekai.ScreenLayer.BootArgBase bootArg)
		{
			LoadPresetLogoImage();
			ScreenBootDone();
		}

		protected override void OnInitComponent()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.HideGrid, HideGridEventData.Default);
			_savePresetButton.onClick.AddListener(OnClickSavePreset);
			_deletePresetButton.onClick.AddListener(OnClickDeletePreset);
			_applyPresetButton.onClick.AddListener(OnClickApplyPreset);
			global::UnityEngine.NetworkReachability internetReachability = global::UnityEngine.Application.internetReachability;
			_worldPassObjectBtn.RemoveAllAndAddListener(GoToWorldPassShop);
			Refresh();
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlotNameRequest> presetSlotNameList = _presetSlotNameList;
			int count = presetSlotNameList.Count;
			presetSlotNameList.Clear();
		}

		private void Refresh()
		{
			_deletePresetButton.enabled = false;
			_savePresetButton.enabled = false;
			_applyPresetButton.enabled = false;
			InitPresetCells();
			InitWorldPass();
		}

		private void LoadPresetLogoImage()
		{
			global::Sekai.AssetBundleLoader assetBundleLoader = global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.LoadAssetBundle("mysekai/ui/mysekai_preset");
			if (assetBundleLoader != null)
			{
				global::UnityEngine.Texture2D texture2D = assetBundleLoader.LoadResource<global::UnityEngine.Texture2D>("txt_preset_line");
				if (texture2D != null)
				{
					_presetLogoImage.texture = texture2D;
				}
			}
			else
			{
				global::CP.LogUtility.LogError("プリセットロゴ名：txt_preset_line is null");
			}
		}

		private void UnloadAssetBundle()
		{
			global::CP.SingletonMonoBehaviour<global::Sekai.AssetManager>.Instance.DisposeImmediate("mysekai/ui/mysekai_preset");
		}

		private void InitPresetCells()
		{
			global::Sekai.ApiData.MasterMysekaiSite masterMysekaiSite = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSite(global::Sekai.Mysekai.Site.SiteManager.Instance.CurrentSiteType);
			object[] args;
			string formatMessage;
			if (masterMysekaiSite != null)
			{
				_currentPresetID = masterMysekaiSite.presetGroupId;
				_sitePresetData = new MysekaiHousingPresetModel().GetPresetSlotDataList(_currentPresetID);
				if (_sitePresetData != null)
				{
					_loadImageCts = new global::System.Threading.CancellationTokenSource[_presetCells.Length];
					MysekaiPresetCell[] presetCells = _presetCells;
					long num = 0L;
					int num2 = 0;
					while (num < presetCells.Length)
					{
						SetupCell(presetCells[(nint)num], num2).Forget();
						presetCells = _presetCells;
						num++;
						num2++;
					}
					if (_selectedCell != null)
					{
						RefreshButtonState(_selectedCell);
					}
					return;
				}
				args = global::System.Array.Empty<object>();
				formatMessage = "不正なGroupIDです";
			}
			else
			{
				args = global::System.Array.Empty<object>();
				formatMessage = "mysekaiSite is null";
			}
			global::CP.LogUtility.LogError(formatMessage, args);
		}

		private async global::Cysharp.Threading.Tasks.UniTask SetupCell(MysekaiPresetCell cell, int index)
		{
			int slotNo = index + 1;
			if (_sitePresetData.SlotDataList.Any((global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlot x) => x.slotNo == slotNo))
			{
				global::System.Threading.CancellationTokenSource[] loadImageCts = _loadImageCts;
				_ = loadImageCts.Length;
				global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref loadImageCts[index]);
				global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlot userMysekaiSiteHousingPresetSlot = _sitePresetData.SlotDataList.FirstOrDefault((global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlot x) => x.slotNo == slotNo);
				cell.SetLoading(isLoading: true);
				cell.Setup(userMysekaiSiteHousingPresetSlot, userMysekaiSiteHousingPresetSlot.slotNo, MysekaiPresetUtility.IsCellLock(slotNo), OnClickSelectCell, OnChangeSlotNameFinish);
				cell.SetTexture(await MysekaiPresetUtility.GetCacheOrDownloadPresetThumbnailTexture(userMysekaiSiteHousingPresetSlot.thumbnailPath, _loadImageCts[index].Token));
			}
			else
			{
				MysekaiPresetCell mysekaiPresetCell = _presetCells[index];
				int num = slotNo;
				mysekaiPresetCell.Setup(null, num, MysekaiPresetUtility.IsCellLock(num), OnClickSelectCell, OnChangeSlotNameFinish);
				_presetCells[index].SetTexture(null);
			}
		}

		private void InitWorldPass()
		{
			_worldPassObject.SetActive(value: false);
			_worldPassDescriptionObject.SetActive(value: false);
			_worldPassLimitTimeDeleteObject.SetActive(value: false);
			SetWorldPassPresetInfo();
		}

		private void SetWorldPassPresetInfo()
		{
			global::Sekai.ApiData.UserMysekaiColorfulPass userMysekaiColorfulPass = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserMysekaiColorfulPass();
			if (userMysekaiColorfulPass != null && global::Sekai.TimeUtility.GetCurrentTime() > global::Sekai.TimeUtility.TimestampToDateTime(userMysekaiColorfulPass.expiredAt) && global::System.Linq.Enumerable.Skip(source: _presetCells, count: global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMysekaiSiteHousingPreset().slotNoUpperLimit).Any((MysekaiPresetCell cell) => cell.HasData()))
			{
				_worldPassDescriptionObject.SetActive(value: true);
				_worldPassLimitTimeDeleteObject.SetActive(value: true);
				global::System.DateTime dateTime = global::Sekai.TimeUtility.TimestampToDateTime(userMysekaiColorfulPass.expiredAt).AddDays(global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMysekaiColorfulPass().mysekaiSiteHousingPresetSlotExpireDays);
				_worldPassLimitTimeDeleteObject.GetComponentInChildren<global::Sekai.UI.CustomTextMesh>()?.SetText(dateTime.ToString("yyyy/MM/dd hh:mm") + "まで");
			}
		}

		private void OnChangeSlotNameFinish(int slotID, string changedName)
		{
			int slotID2 = slotID;
			if (MysekaiPresetUtility.IsCellLock(slotID))
			{
				MysekaiPresetUtility.ShowSlotLockExpiredPassDialog();
				Refresh();
				return;
			}
			global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlotNameRequest userMysekaiSiteHousingPresetSlotNameRequest = _presetSlotNameList.FirstOrDefault((global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlotNameRequest x) => x.slotNo == slotID2);
			if (userMysekaiSiteHousingPresetSlotNameRequest != null)
			{
				userMysekaiSiteHousingPresetSlotNameRequest.name = changedName;
				return;
			}
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlotNameRequest> presetSlotNameList = _presetSlotNameList;
			global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlotNameRequest userMysekaiSiteHousingPresetSlotNameRequest2 = new global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlotNameRequest();
			userMysekaiSiteHousingPresetSlotNameRequest2.mysekaiSiteHousingPresetGroupId = _currentPresetID;
			int slotNo = slotID2;
			userMysekaiSiteHousingPresetSlotNameRequest2.name = changedName;
			userMysekaiSiteHousingPresetSlotNameRequest2.slotNo = slotNo;
			presetSlotNameList.Add(userMysekaiSiteHousingPresetSlotNameRequest2);
		}

		private void OnClickApplyPreset()
		{
			ApplyPresetProcessAsync().Forget();
		}

		private async global::Cysharp.Threading.Tasks.UniTask ApplyPresetProcessAsync()
		{
			if (_selectedCell == null)
			{
				return;
			}
			if (MysekaiPresetUtility.IsCellLock(_selectedCell.SlotID))
			{
				MysekaiPresetUtility.ShowSlotLockExpiredPassDialog();
				Refresh();
				return;
			}
			global::Sekai.ApiData.UserMysekaiSiteHousingLayout[] cloneUserData = MysekaiPresetUtility.CloneUserMysekaiSiteHousingLayout();
			global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlot data = _sitePresetData.SlotDataList.FirstOrDefault((global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlot x) =>
			{
				MysekaiPresetCell selectedCell = _selectedCell;
				return x.slotNo == selectedCell.SlotID;
			});
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData> presetDataClone = MysekaiPresetUtility.CloneUserMysekaiSiteHousingLayoutDatas(data.mysekaiSiteHousingLayouts);
			global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData> appearanceDataClone = MysekaiPresetUtility.CloneMysekaiFixtureSurfaceAppearanceDatas(data.mysekaiFixtureSurfaceAppearances);
			int siteId = global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSite().SiteModel.SiteId;
			if (IsAllowedToApplyPreset(global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSite().SiteModel.SiteType, data.mysekaiSiteHousingLayouts))
			{
				global::System.Collections.Generic.List<global::Sekai.FixtureShortageDialogCell.FixtureShortageDialogCellData> needCountBlockList = GetNeedCountBlockList(siteId, presetDataClone, cloneUserData);
				if (!needCountBlockList.IsNullOrEmpty())
				{
					ShowFixtureShortageDialog(needCountBlockList);
					return;
				}
				await FetchFromAnotherSiteIfNeeded(siteId, data.mysekaiSiteHousingLayouts, cloneUserData);
				int num = ((!(await IsAllHaveFixture(presetDataClone))) ? 1 : (((!IsAllHaveAppearance(data.mysekaiFixtureSurfaceAppearances)) ? 1 : 0) & 1));
				bool flag = MysekaiPresetUtility.IsNeedFetchFromAnotherSite();
				if (((flag ? 1 : 0) & num) != 0)
				{
					global::System.Action action2 = default;
					ShowIsNeedFetchFromAnotherSiteDialog(() =>
					{
						global::System.Action action = action2;
						ScreenLayerMysekaiPreset screenLayerMysekaiPreset = this;
						if (action == null)
						{
							action = (action2 = () =>
							{
								OnClickApplyOk(presetDataClone, appearanceDataClone);
							});
						}
						screenLayerMysekaiPreset.ShowIsNotAllHaveFixtureDialog(action);
					});
				}
				else if (flag)
				{
					ShowIsNeedFetchFromAnotherSiteDialog(() =>
					{
						OnClickApplyOk(presetDataClone, appearanceDataClone);
					});
				}
				else if (num != 0)
				{
					ShowIsNotAllHaveFixtureDialog(() =>
					{
						OnClickApplyOk(presetDataClone, appearanceDataClone);
					});
				}
				else
				{
					ShowApplyConfirmDialog(string.Format(global::Sekai.WordingManager.Get("WORD_PRESET_SET_CONFIRMATION"), _selectedCell.GetLayoutName()), () =>
					{
						OnClickApplyOk(presetDataClone, appearanceDataClone);
					}, null);
				}
			}
			else
			{
				ShowErrorDialog(MysekaiPresetUtility.GetHouseFixtureDataFromLayoutData(data.mysekaiSiteHousingLayouts));
			}
		}

		private void ShowIsNeedFetchFromAnotherSiteDialog(global::System.Action next)
		{
			ShowApplyConfirmDialog(string.Format(global::Sekai.WordingManager.Get("WORD_PRESET_HAD_BEEN_SET_CONFIRMATION"), _selectedCell.GetLayoutName()), next, null);
		}

		private void ShowIsNotAllHaveFixtureDialog(global::System.Action next)
		{
			ShowApplyConfirmDialog(string.Format(global::Sekai.WordingManager.Get("WORD_PRESET_NO_HAVE_CONFIRMATION"), _selectedCell.GetLayoutName()), next, null);
		}

		private void ShowFixtureShortageDialog(global::System.Collections.Generic.List<global::Sekai.FixtureShortageDialogCell.FixtureShortageDialogCellData> needBlockList)
		{
			global::Sekai.FixtureShortageDialog fixtureShortageDialog = global::Sekai.ScreenManager.Instance.Show1ButtonDialog<global::Sekai.FixtureShortageDialog>(global::Sekai.DialogType.FixtureShortageDialog, "WORD_SHORTAGE_FIXTURE_FOR_PRESET", "WORD_CLOSE", null);
			if (!(fixtureShortageDialog == null))
			{
				fixtureShortageDialog.Setup(needBlockList);
			}
		}

		[global::JetBrains.Annotations.CanBeNullAttribute]
		private static global::System.Collections.Generic.List<global::Sekai.FixtureShortageDialogCell.FixtureShortageDialogCellData> GetNeedCountBlockList(int currentSiteId, global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData> presetData, global::Sekai.ApiData.UserMysekaiSiteHousingLayout[] cloneUserData)
		{
			global::System.Collections.Generic.List<global::Sekai.FixtureShortageDialogCell.FixtureShortageDialogCellData> list2;
			if (!presetData.All((global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData x) => x.mysekaiFixtures.Count < 1))
			{
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiFixtureLayout> list = ExtractUniqueFixtures(presetData);
				if (list.Count == 0)
				{
					list2 = null;
				}
				else
				{
					list2 = new global::System.Collections.Generic.List<global::Sekai.FixtureShortageDialogCell.FixtureShortageDialogCellData>();
					foreach (global::Sekai.ApiData.UserMysekaiFixtureLayout item in list)
					{
						if (MysekaiFixtureUtility.IsBlock(item.mysekaiFixtureId))
						{
							int num = CalculateShortageQuantity(item, currentSiteId, presetData, cloneUserData);
							if (num >= 1)
							{
								list2.Add(new global::Sekai.FixtureShortageDialogCell.FixtureShortageDialogCellData(item, num));
							}
						}
					}
				}
			}
			else
			{
				list2 = null;
			}
			return list2;
			static int CalculateShortageQuantity(global::Sekai.ApiData.UserMysekaiFixtureLayout fixture, int currentSiteId2, global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData> presetData2, global::Sekai.ApiData.UserMysekaiSiteHousingLayout[] userData)
			{
				int num2 = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.GetUserMysekaiFixture(fixture.mysekaiFixtureId, fixture.textureId)?.quantity ?? 0;
				MysekaiPresetModel normalFixturePresetModel = MysekaiPresetUtility.GetNormalFixturePresetModel(presetData2, userData, fixture, currentSiteId2);
				return normalFixturePresetModel.OtherSiteUseCount - num2 + normalFixturePresetModel.NeedCount;
			}
			static global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiFixtureLayout> ExtractUniqueFixtures(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData> layouts)
			{
				global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiFixtureLayout> list3 = new global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiFixtureLayout>();
				global::System.Collections.Generic.HashSet<(int, int)> hashSet = new global::System.Collections.Generic.HashSet<(int, int)>();
				foreach (global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData layout in layouts)
				{
					foreach (global::Sekai.ApiData.UserMysekaiFixtureLayout mysekaiFixture in layout.mysekaiFixtures)
					{
						int mysekaiFixtureId = mysekaiFixture.mysekaiFixtureId;
						int textureId = mysekaiFixture.textureId;
						(int, int) tuple = default;
						if (hashSet.Add((mysekaiFixtureId, textureId)))
						{
							list3.Add(mysekaiFixture);
						}
					}
				}
				return list3;
			}
		}

		private static bool IsAllowedToApplyPreset(global::Sekai.MysekaiSiteType siteType, global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData> layouts)
		{
			if (siteType != global::Sekai.MysekaiSiteType.home_site)
			{
				return (uint)(siteType + -1) < 3u;
			}
			return MysekaiPresetUtility.IsHouseIncludedInLayout(global::Sekai.MysekaiSiteType.home_site, layouts);
		}

		private void ShowErrorDialog(global::Sekai.ApiData.MasterMysekaiFixture masterFixture)
		{
			global::Sekai.Common1ButtonDialog common1ButtonDialog = global::Sekai.ScreenManager.Instance.Show1ButtonDialog<global::Sekai.Common1ButtonDialog>(global::Sekai.DialogType.Common1ButtonDialog, "WORD_ERROR", "", "WORD_OK", null, global::Sekai.DisplayLayerType.Layer_Overlay);
			object[] array = new object[1];
			string text = masterFixture.name;
			if (text != null)
			{
				array[0] = text;
				common1ButtonDialog.SetWordingText("MSG_NOT_HOUSE_INCLUDED_IN_PRESET", array);
			}
			else
			{
				array[0] = text;
				common1ButtonDialog.SetWordingText("MSG_NOT_HOUSE_INCLUDED_IN_PRESET", array);
			}
		}

		private void ShowApplyConfirmDialog(string description, global::System.Action onClickOk, global::System.Action onClickCancel)
		{
			global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.MysekaiPresetConfirmationDialog>(global::Sekai.DialogType.MysekaiPresetConfirmationDialog, onClickOk, onClickCancel).Setup(_selectedCell.GetTexture(), description, global::Sekai.WordingManager.Get("WORD_PRESET_SETUP"));
		}

		private void OnClickApplyOk(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData> mysekaiSiteHousingLayouts, global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData> mysekaiFixtureSurfaceAppearances)
		{
			if (!MysekaiPresetUtility.IsCellLock(_selectedCell.SlotID))
			{
				if (MysekaiPresetUtility.IsOverLimitMaxLayout(mysekaiSiteHousingLayouts))
				{
					OpenSubWindowsDialog(global::Sekai.WordingManager.Get("WORD_PRESET_COUNT_MAX"));
				}
				else
				{
					ExecutePostUserMysekaiPresetApplyApiAsync(mysekaiSiteHousingLayouts, mysekaiFixtureSurfaceAppearances).Forget();
				}
			}
			else
			{
				MysekaiPresetUtility.ShowSlotLockExpiredPassDialog();
				Refresh();
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask ExecutePostUserMysekaiPresetApplyApiAsync(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData> mysekaiSiteHousingLayouts, global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData> mysekaiFixtureSurfaceAppearances)
		{
			global::Sekai.ApiData.UserMysekaiHousingEditLayoutRequest requestData = CreatePresetApplyRequestData(mysekaiSiteHousingLayouts, mysekaiFixtureSurfaceAppearances);
			global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiHousingEditLayoutRequest> list = new global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiHousingEditLayoutRequest>();
			list.Add(requestData);
			(bool, global::Sekai.ApiData.UserMysekaiHousingEditLayoutResponse) tuple = await MysekaiPresetUtility.ExecutePostUserMysekaiPresetApplyApi(list, _currentPresetID, _selectedCell.SlotID);
			if (tuple.Item1)
			{
				await RefreshLayoutAsync(requestData, tuple.Item2);
			}
		}

		private global::Sekai.ApiData.UserMysekaiHousingEditLayoutRequest CreatePresetApplyRequestData(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData> mysekaiSiteHousingLayouts, global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData> mysekaiFixtureSurfaceAppearances)
		{
			global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlot userMysekaiSiteHousingPresetSlot = _sitePresetData.SlotDataList.FirstOrDefault((global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlot x) =>
			{
				MysekaiPresetCell selectedCell = _selectedCell;
				return x.slotNo == selectedCell.SlotID;
			});
			global::Sekai.ApiData.UserMysekaiSiteHousingLayoutEdit userMysekaiSiteHousingLayoutEdit = new global::Sekai.ApiData.UserMysekaiSiteHousingLayoutEdit();
			userMysekaiSiteHousingLayoutEdit.mysekaiSiteHousingLayouts = new global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData>();
			userMysekaiSiteHousingLayoutEdit.mysekaiFixtureSurfaceAppearances = new global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData>();
			userMysekaiSiteHousingLayoutEdit.mysekaiSiteHousingLayouts = mysekaiSiteHousingLayouts;
			userMysekaiSiteHousingLayoutEdit.mysekaiFixtureSurfaceAppearances = mysekaiFixtureSurfaceAppearances;
			global::Sekai.ApiData.UserMysekaiHousingEditLayoutRequest userMysekaiHousingEditLayoutRequest = new global::Sekai.ApiData.UserMysekaiHousingEditLayoutRequest();
			int currentSiteId = global::Sekai.Mysekai.Site.SiteManager.Instance.GetCurrentSiteId();
			userMysekaiHousingEditLayoutRequest.userMysekaiSiteHousingLayout = userMysekaiSiteHousingLayoutEdit;
			userMysekaiHousingEditLayoutRequest.mysekaiSiteId = currentSiteId;
			int mysekaiPhenomenaId = userMysekaiSiteHousingPresetSlot.mysekaiPhenomenaId;
			int? num = null;
			userMysekaiHousingEditLayoutRequest.mysekaiPhenomenaId = mysekaiPhenomenaId;
			return userMysekaiHousingEditLayoutRequest;
		}

		private async global::Cysharp.Threading.Tasks.UniTask RefreshLayoutAsync(global::Sekai.ApiData.UserMysekaiHousingEditLayoutRequest request, global::Sekai.ApiData.UserMysekaiHousingEditLayoutResponse response)
		{
			OpenSubWindowsDialog(global::Sekai.WordingManager.Get("WORD_PRESET_SET_FINISH"));
			await global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FixtureManager>.Instance.GetHouseView().ResetAnimation();
			await SiteLayoutLoader.ReloadPlayerLayoutDataAsyncAll();
			OnHousingEditLayoutResponseEventData eventData = new OnHousingEditLayoutResponseEventData(request.mysekaiSiteId, response);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.Multi.MysekaiMultiplayRoomController>.Instance.Room.SendUpdateMysekaiSiteLayout(MysekaiMultiplayController.ALL_LAYOUT_SYNC_ID);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.OnHousingEditLayoutResponse, eventData);
			global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.EventDispatcher>.Instance.Publish(MysekaiEventType.ChangeSiteEnvironment, new global::Sekai.Mysekai.Event.ChangeSiteEnvironmentEventData(request.mysekaiPhenomenaId, changedByPreset: true));
		}

		private void OpenSubWindowsDialog(string description, global::System.Action callBack = null)
		{
			global::Sekai.ScreenManager.Instance.ShowSubWindowDialog<global::Sekai.Scripts.UI.Dialog.PresetSubWindowDialog>(null, callBack, allowCloseExternal: true, global::Sekai.DialogType.PresetSubWindowDialog).Setup(description);
		}

		private void OnClickDeletePreset()
		{
			if (MysekaiPresetUtility.IsCellLock(_selectedCell.SlotID))
			{
				MysekaiPresetUtility.ShowSlotLockExpiredPassDialog();
				Refresh();
			}
			else
			{
				global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.MysekaiPresetConfirmationDialog>(global::Sekai.DialogType.MysekaiPresetConfirmationDialog, OnDeleteClickOk, null).Setup(_selectedCell.GetTexture(), global::Sekai.WordingManager.GetFormat("WORD_PRESET_DELETE_CONFIRMATION", _selectedCell.GetLayoutName()), global::Sekai.WordingManager.Get("WORD_DELETE"));
			}
		}

		private void OnDeleteClickOk()
		{
			if (MysekaiPresetUtility.IsCellLock(_selectedCell.SlotID))
			{
				MysekaiPresetUtility.ShowSlotLockExpiredPassDialog();
				Refresh();
			}
			else
			{
				new MysekaiPresetService().SendDeletePresetCell(slotID: _selectedCell.SlotID, groupID: _currentPresetID, onDeletePresetCell: OnDeletedPresetCell);
			}
		}

		private void OnDeletedPresetCell(global::Sekai.APICore<global::Sekai.EmptyRequest, global::Sekai.SuiteUser> core)
		{
			if (core.Result.State == global::Sekai.APIState.SuccessComplete)
			{
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(core.Response);
				global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlot targetData = _sitePresetData.SlotDataList.FirstOrDefault((global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlot x) =>
				{
					MysekaiPresetCell selectedCell2 = _selectedCell;
					return x.slotNo == selectedCell2.SlotID;
				});
				MysekaiPresetUtility.DeletePresetThumbnailCache(targetData.thumbnailPath);
				bool flag = _sitePresetData.SlotDataList.Remove(targetData);
				global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlotNameRequest item = _presetSlotNameList.FirstOrDefault((global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlotNameRequest x) =>
				{
					global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlot userMysekaiSiteHousingPresetSlot = targetData;
					return x.slotNo == userMysekaiSiteHousingPresetSlot.slotNo;
				});
				bool flag2 = _presetSlotNameList.Remove(item);
				_selectedCell.SetTexture(null);
				MysekaiPresetCell selectedCell = _selectedCell;
				selectedCell.Setup(null, selectedCell.SlotID, selectedCell.IsCellLock, OnClickSelectCell, OnChangeSlotNameFinish);
				OpenSubWindowsDialog(global::Sekai.WordingManager.Get("WORD_PRESET_DELETE_FINISH"));
				RefreshButtonState(_selectedCell);
			}
			else
			{
				global::CP.LogUtility.LogError($"DeletePresetFailed > State : {core.CurrentState}, ResponseText : {core.HttpInfo.ResponseText}");
			}
		}

		private void OnClickSavePreset()
		{
			if (_selectedCell == null)
			{
				return;
			}
			if (MysekaiPresetUtility.IsCellLock(_selectedCell.SlotID))
			{
				MysekaiPresetUtility.ShowSlotLockExpiredPassDialog();
				Refresh();
			}
			else if (global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.ExistsInstance)
			{
				MysekaiPresetCell selectedCell = _selectedCell;
				if (!selectedCell.IsCellLock)
				{
					if (!selectedCell.HasData())
					{
						OnSaveClickOK();
						return;
					}
					global::Sekai.ScreenManager.Instance.Show2ButtonDialog<global::Sekai.MysekaiPresetConfirmationDialog>(global::Sekai.DialogType.MysekaiPresetConfirmationDialog, OnSaveClickOK, null).Setup(_selectedCell.GetTexture(), global::Sekai.WordingManager.GetFormat("WORD_PRESET_OVERWRITE_CONFIRMATION", _selectedCell.GetLayoutName()), global::Sekai.WordingManager.Get("WORD_SAVE"));
				}
				else
				{
					OnSaveClickOK();
				}
			}
			else
			{
				global::CP.LogUtility.LogError("FieldCameraManagerのインスタンスが存在しません。");
			}
		}

		private void OnSaveClickOK()
		{
			if (MysekaiPresetUtility.IsCellLock(_selectedCell.SlotID))
			{
				MysekaiPresetUtility.ShowSlotLockExpiredPassDialog();
				Refresh();
				return;
			}
			MysekaiScreenShotCreator mysekaiScreenShotCreator = new MysekaiScreenShotCreator(global::CP.SingletonMonoBehaviour<global::Sekai.Mysekai.FieldCameraManager>.Instance.FieldCamera.ViewCamera);
			global::UnityEngine.Texture2D texture2D = mysekaiScreenShotCreator.CaptureScreenShot();
			if (texture2D == null)
			{
				global::CP.LogUtility.LogError("スクリーンショット作成失敗");
				return;
			}
			string text = mysekaiScreenShotCreator.EncodePresetTexture(texture2D);
			UnityEngine.Object.Destroy(texture2D);
			if (text != null)
			{
				new MysekaiPresetService().SendSetPresetCell(slotID: _selectedCell.SlotID, encodeThumbnail: text, groupID: _currentPresetID, openSetPresetConfirmationDialog: OnSavedPreset);
			}
		}

		private void OnSavedPreset(global::Sekai.APICore<global::Sekai.ApiData.UserMysekaiSiteHousingPresetSaveRequest, global::Sekai.SuiteUser> apiCore)
		{
			if (apiCore.Result.State == global::Sekai.APIState.SuccessComplete)
			{
				MysekaiPresetUtility.DeletePresetThumbnailCache(_selectedCell.ThumbnailPath);
				global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UpdateAll(apiCore.Response);
				_sitePresetData = new MysekaiHousingPresetModel().GetPresetSlotDataList(_currentPresetID);
				UpdateCell().Forget();
				OpenSubWindowsDialog(global::Sekai.WordingManager.Get("WORD_PRESET_SAVE_FINISH"));
				RefreshButtonState(_selectedCell);
			}
			else
			{
				global::CP.LogUtility.LogError($"SavePresetFailed > State : {apiCore.CurrentState}, ResponseText : {apiCore.HttpInfo.ResponseText}");
			}
		}

		private async global::Cysharp.Threading.Tasks.UniTask UpdateCell()
		{
			global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlot data = _sitePresetData.SlotDataList.FirstOrDefault((global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlot x) =>
			{
				MysekaiPresetCell selectedCell2 = _selectedCell;
				return x.slotNo == selectedCell2.SlotID;
			});
			global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlot userMysekaiSiteHousingPresetSlot = data;
			if (userMysekaiSiteHousingPresetSlot != null)
			{
				global::System.Threading.CancellationTokenSource[] loadImageCts = _loadImageCts;
				int slotNo = userMysekaiSiteHousingPresetSlot.slotNo;
				_ = loadImageCts.Length;
				global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate(ref loadImageCts[slotNo + -1]);
				global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlotNameRequest userMysekaiSiteHousingPresetSlotNameRequest = _presetSlotNameList.FirstOrDefault((global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlotNameRequest x) =>
				{
					global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlot userMysekaiSiteHousingPresetSlot4 = data;
					return x.slotNo == userMysekaiSiteHousingPresetSlot4.slotNo;
				});
				global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlot userMysekaiSiteHousingPresetSlot2 = data;
				userMysekaiSiteHousingPresetSlot2.name = ((userMysekaiSiteHousingPresetSlotNameRequest == null) ? userMysekaiSiteHousingPresetSlot2.name : userMysekaiSiteHousingPresetSlotNameRequest.name);
				_selectedCell.SetLoading(isLoading: true);
				MysekaiPresetCell selectedCell = _selectedCell;
				selectedCell.Setup(data, selectedCell.SlotID, isLock: false, OnClickSelectCell, OnChangeSlotNameFinish);
				global::Sekai.ApiData.UserMysekaiSiteHousingPresetSlot userMysekaiSiteHousingPresetSlot3 = data;
				if (userMysekaiSiteHousingPresetSlot3 == null)
				{
					throw new global::System.NullReferenceException();
				}
				global::UnityEngine.Texture2D texture = await MysekaiPresetUtility.GetCacheOrDownloadPresetThumbnailTexture(userMysekaiSiteHousingPresetSlot3.thumbnailPath, _loadImageCts[slotNo + -1].Token);
				_selectedCell.SetTexture(texture);
			}
		}

		private void GoToWorldPassShop()
		{
			
			global::Sekai.ScreenManager.Instance.PushUIScreen(global::Sekai.MenuScreenType.CrystalShop);
		}

		private async global::Cysharp.Threading.Tasks.UniTask<bool> IsAllHaveFixture(global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData> layouts)
		{
			bool result;
			if (!layouts.IsNullOrEmpty())
			{
				await global::Cysharp.Threading.Tasks.UniTask.SwitchToThreadPool();
				bool flag = MysekaiPresetUtility.HasNormalFixture(layouts);
				bool flag2 = MysekaiPresetUtility.HasCanvasFixture(layouts);
				if (flag)
				{
				}
				bool flag3 = MysekaiPresetUtility.HasPhotoFixture(layouts);
				if (flag && flag2)
				{
				}
				bool flag4 = MysekaiPresetUtility.HasCollectionFixture(layouts);
				if (flag && flag2 && flag3)
				{
				}
				bool flag5 = MysekaiPresetUtility.HasPenlightFixture(layouts);
				if (flag && flag2 && flag3 && flag4)
				{
				}
				bool flag6 = MysekaiPresetUtility.HasHonorFixture(layouts);
				if (flag && flag2 && flag3 && flag4 && flag5)
				{
				}
				bool flag7 = MysekaiPresetUtility.HasBondsHonorFixture(layouts);
				if (flag && flag2 && flag3 && flag4 && flag5 && flag6)
				{
				}
				bool flag8 = MysekaiPresetUtility.HasRecordJacketFixture(layouts);
				if (flag && flag2 && flag3 && flag4 && flag5 && flag6 && flag7)
				{
				}
				bool flag9 = MysekaiPresetUtility.HasGrowingPlantFixture(layouts);
				if (flag && flag2 && flag3 && flag4 && flag5 && flag6 && flag7 && flag8)
				{
				}
				bool flag10 = MysekaiPresetUtility.RemoveExcessCustomFixturesByBase(layouts);
				bool hasFixture = flag && flag2 && flag3 && flag4 && flag5 && flag6 && flag7 && flag8 && flag9 && flag10;
				await global::Cysharp.Threading.Tasks.UniTask.SwitchToMainThread();
				result = hasFixture;
			}
			else
			{
				result = false;
			}
			return result;
		}

		private bool IsAllHaveAppearance(global::System.Collections.Generic.List<global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData> appearances)
		{
			if (appearances.IsNullOrEmpty())
			{
				return true;
			}
			return appearances.All((global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData x) => global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.UserMysekaiFixtures.Any((global::Sekai.ApiData.UserMysekaiFixture y) =>
			{
				global::Sekai.ApiData.MysekaiFixtureSurfaceAppearanceData mysekaiFixtureSurfaceAppearanceData = x;
				return y.mysekaiFixtureId == mysekaiFixtureSurfaceAppearanceData.mysekaiFixtureId && y.textureId == mysekaiFixtureSurfaceAppearanceData.textureId && y.quantity > 0;
			}));
		}

		private async global::Cysharp.Threading.Tasks.UniTask FetchFromAnotherSiteIfNeeded(int currentSiteId, global::System.Collections.Generic.List<global::Sekai.ApiData.UserMysekaiSiteHousingLayoutData> presetData, global::Sekai.ApiData.UserMysekaiSiteHousingLayout[] cloneUserData)
		{
			await global::Cysharp.Threading.Tasks.UniTask.SwitchToThreadPool();
			MysekaiPresetUtility.ClearChangedHousingEditLayoutRequestList();
			cloneUserData = MysekaiPresetUtility.SortMysekaiSiteHousingLayouts(currentSiteId, cloneUserData);
			MysekaiPresetUtility.ArrangementNormalFixtureRequest(currentSiteId, presetData, cloneUserData);
			MysekaiPresetUtility.ArrangementCanvasFixtureRequest(currentSiteId, presetData, cloneUserData);
			MysekaiPresetUtility.ArrangementPhotoFixtureRequest(currentSiteId, presetData, cloneUserData);
			MysekaiPresetUtility.ArrangementCollectionFixtureRequest(currentSiteId, presetData, cloneUserData);
			MysekaiPresetUtility.ArrangementPenlightFixtureRequest(currentSiteId, presetData, cloneUserData);
			MysekaiPresetUtility.ArrangementHonorFixtureRequest(currentSiteId, presetData, cloneUserData);
			MysekaiPresetUtility.ArrangementBondHonorFixtureRequest(currentSiteId, presetData, cloneUserData);
			MysekaiPresetUtility.ArrangementRecordJacketFixtureRequest(currentSiteId, presetData, cloneUserData);
			MysekaiPresetUtility.ArrangementGrowingPlantFixtureRequest(currentSiteId, presetData, cloneUserData);
			await global::Cysharp.Threading.Tasks.UniTask.SwitchToMainThread();
		}

		private void OnClickSelectCell(MysekaiPresetCell cell)
		{
			if (cell.IsCellLock)
			{
				RefreshButtonState(cell);
				_worldPassObject.SetActive(value: true);
				return;
			}
			if (MysekaiPresetUtility.IsCellLock(cell.SlotID))
			{
				MysekaiPresetUtility.ShowSlotLockExpiredPassDialog();
				Refresh();
				return;
			}
			_worldPassObject.SetActive(value: false);
			SetOffAllSelect();
			cell.SetSelect(isSelected: true);
			_selectedCell = cell;
			RefreshButtonState(cell);
		}

		private void RefreshButtonState(MysekaiPresetCell cell)
		{
			bool isCellLock = cell.IsCellLock;
			global::Sekai.UI.CustomButton deletePresetButton = _deletePresetButton;
			global::Sekai.UI.CustomButton applyPresetButton;
			bool flag;
			if (isCellLock)
			{
				deletePresetButton.enabled = false;
				_savePresetButton.enabled = false;
				applyPresetButton = _applyPresetButton;
				flag = false;
			}
			else
			{
				deletePresetButton.enabled = cell.HasData();
				_savePresetButton.enabled = true;
				applyPresetButton = _applyPresetButton;
				flag = cell.HasData();
			}
			applyPresetButton.enabled = flag;
		}

		private void SetOffAllSelect()
		{
			MysekaiPresetCell[] presetCells = _presetCells;
			if (presetCells.Length < 1)
			{
				return;
			}
			long num = 0L;
			int num2 = 0;
			while (true)
			{
				presetCells[(nint)num].SetSelect(isSelected: false);
				if (num2 + 1 >= presetCells.Length)
				{
					break;
				}
				num = (uint)(num2 + 1);
				num2++;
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
			_savePresetButton.onClick.RemoveAllListeners();
			_deletePresetButton.onClick.RemoveAllListeners();
			_applyPresetButton.onClick.RemoveAllListeners();
			ScreenWillExitDone();
		}

		protected override void OnExitStart()
		{
		}

		protected override void OnExited()
		{
			if (_presetSlotNameList.Count >= 1)
			{
				new MysekaiPresetService().SendChangeNamePresetCell(_presetSlotNameList);
			}
			MysekaiPresetCell[] presetCells = _presetCells;
			global::System.Threading.CancellationTokenSource[] loadImageCts;
			long num3;
			if (presetCells.Length >= 1)
			{
				long num = 0L;
				int num2 = 0;
				while (true)
				{
					presetCells[(nint)num].ClearCache();
					if (num2 + 1 >= presetCells.Length)
					{
						break;
					}
					num = (uint)(num2 + 1);
					num2++;
				}
				loadImageCts = _loadImageCts;
				num3 = 0L;
			}
			else
			{
				loadImageCts = _loadImageCts;
				num3 = 0L;
			}
			while (true)
			{
				int num4 = loadImageCts.Length;
				if (num3 >= num4)
				{
					break;
				}
				if ((uint)num3 >= (uint)num4)
				{
					throw new global::System.IndexOutOfRangeException();
				}
				global::Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose(ref loadImageCts[(nint)num3]);
				loadImageCts = _loadImageCts;
				num3++;
			}
			UnloadAssetBundle();
		}

		protected override void OnExitScene()
		{
		}
	}
}
