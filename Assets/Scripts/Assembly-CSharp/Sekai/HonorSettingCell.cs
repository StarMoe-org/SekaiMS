using System;
using System.Collections.Generic;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class HonorSettingCell : global::Sekai.UI.ListViewItem
	{
		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.RectTransform imageRoot;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomTextMesh settingText;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.GameObject settingObj;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.GameObject currentObject;

		[global::UnityEngine.SerializeField]
		protected global::UnityEngine.GameObject lockObject;

		[global::UnityEngine.SerializeField]
		protected global::Sekai.UI.CustomButton button;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform frame;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.Vector2 frameSizeOffset = new global::UnityEngine.Vector2
		{
			x = -10f,
			y = 12f
		};

		private HonorUtility.ViewData data;

		private HonorSlot _equipSlot;

		private IUIPartsHonor honorImage;

		public HonorUtility.HonorGroupData GroupData { get; private set; }

		public HonorUtility.ViewData Data => data;

		public bool IsLock
		{
			get
			{
				return lockObject.activeSelf;
			}
			set
			{
				lockObject.SetActive(value);
			}
		}

		public bool IsSelected
		{
			get
			{
				return currentObject.activeSelf;
			}
			set
			{
				currentObject.SetActive(value);
			}
		}

		public global::System.Action<global::Sekai.HonorSettingCell> OnClick { get; set; }

		public void Setup(HonorUtility.HonorGroupData groupData, HonorUtility.ViewData viewData, HonorSlot equipSlot, bool fullSize = true)
		{
			GroupData = groupData;
			data = viewData;
			global::Sekai.UI.CustomButton customButton = button;
			_equipSlot = equipSlot;
			customButton.onClick.RemoveAllListeners();
			button.onClick.AddListener(OnClickCell);
			IUIPartsHonor iUIPartsHonor = honorImage;
			if (iUIPartsHonor != null)
			{
				iUIPartsHonor.Release();
				honorImage = null;
			}
			HonorUtility.ViewData viewData2 = data;
			if (viewData2.IsNothing)
			{
				honorImage = HonorUtility.InstantiateEmpty(isText: true, HonorSlot.main, imageRoot);
				settingObj.SetActive(value: false);
			}
			else
			{
				UserHonor userData = viewData2.UserData;
				int level;
				if (userData != null)
				{
					level = userData.level;
				}
				else
				{
					bool flag = viewData2.MasterData.IsLiveMasterHonor();
					viewData2 = data;
					level = (flag ? 1 : 0);
				}
				int honorMissionProgress = HonorUtility.GetHonorMissionProgress(viewData2.MasterData);
				UserProfileHonor profileHonor = HonorUtility.FindEquippedProfileHonor(data.MasterData.groupId);
				honorImage = HonorUtility.Instantiate(data.MasterData, transform: imageRoot, customize: HonorCustomize.FromProfileHonor(profileHonor), level: level, missionProgress: honorMissionProgress, slot: fullSize ? HonorSlot.main : HonorSlot.sub1, size: UIPartsHonorImage.Size.L, emitEffect: false);
				global::UnityEngine.RectTransform rectTransform = frame;
				global::UnityEngine.Vector2 slotSize = HonorUtility.GetSlotSize(fullSize ? HonorSlot.main : HonorSlot.sub1);
				float x = frameSizeOffset.x;
				float y = frameSizeOffset.y;
				rectTransform.sizeDelta = new global::UnityEngine.Vector2
				{
					x = slotSize.x + x,
					y = slotSize.y + y
				};
				UpdateEquipSlotView();
			}
			UpdateLockView();
			SetupLongPress();
			currentObject.SetActive(value: false);
		}

		public void SetupBondsHonor(HonorUtility.HonorGroupData groupData, HonorUtility.ViewData viewData, HonorSlot equipSlot, bool fullSize = true)
		{
			GroupData = groupData;
			data = viewData;
			global::Sekai.UI.CustomButton customButton = button;
			_equipSlot = equipSlot;
			customButton.onClick.RemoveAllListeners();
			button.onClick.AddListener(OnClickCell);
			IUIPartsHonor iUIPartsHonor = honorImage;
			if (iUIPartsHonor != null)
			{
				iUIPartsHonor.Release();
				honorImage = null;
			}
			if (data.IsNothing)
			{
				honorImage = HonorUtility.InstantiateEmpty(isText: true, HonorSlot.main, imageRoot);
				settingObj.SetActive(value: false);
			}
			else
			{
				HonorUtility.ViewData viewData2 = data;
				int level = viewData2.BondsUserData?.level ?? 0;
				global::System.Collections.Generic.List<global::Sekai.MasterBondsHonorWord> list = BondsUtility.FindMasterBondsHonorWordsHasUser(viewData2.BondsMasterData.bondsGroupId);
				MasterBondsHonor[] masterHonors = BondsUtility.GetMasterHonors(data.BondsMasterData.bondsGroupId);
				UserProfileHonor userProfileHonor = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.userProfileHonors.FirstOrDefault((UserProfileHonor profileHonor) => masterHonors.Any((MasterBondsHonor master) =>
				{
					UserProfileHonor userProfileHonor2 = profileHonor;
					return master.id == userProfileHonor2.honorId;
				}));
				MasterBondsHonor bondsMasterData;
				HonorViewType viewType;
				int wordId;
				global::UnityEngine.RectTransform rectTransform;
				if (userProfileHonor != null)
				{
					bondsMasterData = data.BondsMasterData;
					viewType = userProfileHonor.BondsViewType;
					wordId = userProfileHonor.bondsHonorWordId;
					rectTransform = imageRoot;
				}
				else
				{
					list.Sort((MasterBondsHonorWord a, MasterBondsHonorWord b) => a.seq - b.seq);
					bondsMasterData = data.BondsMasterData;
					bool configurableUnitVirtualSinger = bondsMasterData.configurableUnitVirtualSinger;
					wordId = ((list.Count >= 1) ? list[0].id : 0);
					rectTransform = imageRoot;
					viewType = (configurableUnitVirtualSinger ? HonorViewType.normal_unit_virtual_singer : HonorViewType.normal);
				}
				honorImage = HonorUtility.Instantiate(bondsMasterData, viewType, level, wordId, fullSize ? HonorSlot.main : HonorSlot.sub1, rectTransform, UIPartsHonorImage.Size.L, emitEffect: false);
				global::UnityEngine.RectTransform rectTransform2 = frame;
				global::UnityEngine.Vector2 slotSize = HonorUtility.GetSlotSize(fullSize ? HonorSlot.main : HonorSlot.sub1);
				float x = frameSizeOffset.x;
				float y = frameSizeOffset.y;
				rectTransform2.sizeDelta = new global::UnityEngine.Vector2
				{
					x = slotSize.x + x,
					y = slotSize.y + y
				};
				UpdateEquipSlotView();
			}
			UpdateLockView();
			SetupLongPress();
			currentObject.SetActive(value: false);
		}

		private void UpdateEquipSlotView()
		{
			HonorSlot equipSlot = _equipSlot;
			if ((uint)equipSlot <= 3u)
			{
				global::Sekai.UI.CustomTextMesh customTextMesh;
				string wordingText;
				switch (equipSlot)
				{
				case HonorSlot.sub2:
					settingObj.SetActive(value: true);
					customTextMesh = settingText;
					wordingText = "WORD_HONOR_EQUIPPED_SUB2";
					goto IL_00f2;
				case HonorSlot.sub1:
					settingObj.SetActive(value: true);
					customTextMesh = settingText;
					wordingText = "WORD_HONOR_EQUIPPED_SUB1";
					goto IL_00f2;
				case HonorSlot.main:
					settingObj.SetActive(value: true);
					customTextMesh = settingText;
					wordingText = "WORD_HONOR_EQUIPPED_MAIN";
					goto IL_00f2;
				default:
					{
						settingObj.SetActive(value: false);
						break;
					}
					IL_00f2:
					customTextMesh.SetWordingText(wordingText);
					break;
				}
			}
		}

		private void UpdateLockView()
		{
			HonorUtility.ViewData viewData = data;
			if (viewData.IsNothing)
			{
				lockObject.SetActive(value: false);
			}
			else if (viewData.UserData == null && viewData.BondsUserData == null)
			{
				lockObject.SetActive(value: true);
				honorImage.Enabled = false;
			}
			else
			{
				lockObject.SetActive(value: false);
				honorImage.Enabled = true;
			}
		}

		private void SetupLongPress()
		{
			if (!lockObject.activeSelf)
			{
				if (data.IsNothing)
				{
					button.EnableLongPress = false;
					return;
				}
				global::Sekai.UI.CustomButton customButton = button;
				customButton.EnableLongPress = true;
				customButton.OnLongPressEvent = OnLongPress;
			}
			else
			{
				button.EnableLongPress = false;
			}
		}

		private void OnLongPress()
		{
			switch (data.HonorType)
			{
			case HonorType.normal:
				SetupHonorInfoDialog();
				break;
			case HonorType.bonds:
				SetupBondsHonorInfoDialog();
				break;
			}
		}

		private void SetupHonorInfoDialog()
		{
			bool activeSelf = lockObject.activeSelf;
			HonorReleaseInfoSubWindowDialog honorReleaseInfoSubWindowDialog = ScreenManager.Instance.ShowSubWindowDialog<HonorReleaseInfoSubWindowDialog>(null, null, allowCloseExternal: true, DialogType.HonorReleaseInfoSubWindowDialog);
			HonorUtility.ViewData viewData = data;
			MasterHonor masterData = viewData.MasterData;
			int level;
			if (activeSelf)
			{
				bool existsLevels = masterData.ExistsLevels;
				HonorUtility.ViewData viewData2 = data;
				level = ((!existsLevels) ? 1 : viewData2.MasterData.levels[0].level);
				masterData = viewData2.MasterData;
			}
			else
			{
				level = viewData.UserData.level;
			}
			honorReleaseInfoSubWindowDialog.Setup(masterData, level);
		}

		private void SetupBondsHonorInfoDialog()
		{
			bool activeSelf = lockObject.activeSelf;
			HonorReleaseInfoSubWindowDialog honorReleaseInfoSubWindowDialog = ScreenManager.Instance.ShowSubWindowDialog<HonorReleaseInfoSubWindowDialog>(null, null, allowCloseExternal: true, DialogType.HonorReleaseInfoSubWindowDialog);
			HonorUtility.ViewData viewData = data;
			if (activeSelf)
			{
				bool existsLevels = viewData.MasterData.ExistsLevels;
				HonorUtility.ViewData viewData2 = data;
				honorReleaseInfoSubWindowDialog.Setup(viewData2.MasterData, (!existsLevels) ? 1 : viewData2.MasterData.levels[0].level);
			}
			else
			{
				honorReleaseInfoSubWindowDialog.Setup(viewData.BondsMasterData, viewData.BondsUserData.level);
			}
		}

		private void OnClickCell()
		{
			if (lockObject.activeSelf)
			{
				HonorReleaseInfoSubWindowDialog honorReleaseInfoSubWindowDialog = ScreenManager.Instance.ShowSubWindowDialog<HonorReleaseInfoSubWindowDialog>(null, null, allowCloseExternal: true, DialogType.HonorReleaseInfoSubWindowDialog);
				bool existsLevels = data.MasterData.ExistsLevels;
				HonorUtility.ViewData viewData = data;
				honorReleaseInfoSubWindowDialog.Setup(viewData.MasterData, (!existsLevels) ? 1 : viewData.MasterData.levels[0].level);
			}
			else
			{
				OnClick?.Invoke(this);
			}
		}
	}
}
