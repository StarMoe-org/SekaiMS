using System;
using System.Collections.Generic;
using System.Linq;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class VirtualLiveSettingSkinPage : VirtualLiveSettingPageBase
	{
		public enum SkinType
		{
			Coordinate,
			Costume,
			Accessory
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UIPartsTabGroup tabGroup;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.ListView listView;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomText emptyMessage;

		[global::UnityEngine.SerializeField]
		private TweenRotation newBadgeMaster;

		private global::System.Collections.Generic.List<global::Sekai.AvatarSkinCell.CostumeViewData> costumeDatas = new global::System.Collections.Generic.List<global::Sekai.AvatarSkinCell.CostumeViewData>();

		private global::System.Collections.Generic.List<global::Sekai.AvatarSkinCell.AccessoryViewData> accessoryDatas = new global::System.Collections.Generic.List<global::Sekai.AvatarSkinCell.AccessoryViewData>();

		private global::System.Collections.Generic.List<global::Sekai.AvatarSkinCell.CoordinateViewData> coordinateDatas = new global::System.Collections.Generic.List<global::Sekai.AvatarSkinCell.CoordinateViewData>();

		private global::System.Collections.Generic.List<global::Sekai.AvatarSkinCell.ViewData> currentDatas = new global::System.Collections.Generic.List<global::Sekai.AvatarSkinCell.ViewData>();

		private AvatarSkinCell.ViewData currentData;

		private SkinType currentSkinType;

		public global::System.Action OnTabChanged;

		public override void Show()
		{
			gameObject.SetActive(value: true);
			listView.SetContentPosition(global::UnityEngine.Vector2.zero);
			AvatarSkinCell.ViewData viewData = currentData;
			global::CP.SystemUtility.SafeCallback(OnShowed, viewData != null && !viewData.IsSettingUp, this);
		}

		public override void Hide()
		{
			gameObject.SetActive(value: false);
		}

		public override void Setup()
		{
			InitializeData();
			InitializeTab();
		}

		public override void InitializeData()
		{
			if (EnableChangedData)
			{
				CreateData();
			}
		}

		private void CreateData()
		{
			UserAvatar avatar = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.avatar;
			global::System.Collections.Generic.List<global::Sekai.AvatarSkinCell.CostumeViewData> list = costumeDatas;
			int count = list.Count;
			list.Clear();
			UserAvatarCostume[] avatarCostumes = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.avatarCostumes;
			if (avatarCostumes.Length >= 1)
			{
				long num = 0L;
				while (true)
				{
					AvatarSkinCell.CostumeViewData costumeViewData = new AvatarSkinCell.CostumeViewData(avatarCostumes[(nint)num]);
					bool hasValue = ((int?)avatar.avatarCostumeId).HasValue;
					sbyte b = (sbyte)((hasValue && costumeViewData.CostumeId == ((int?)avatar.avatarCostumeId).GetValueOrDefault()) ? 1 : ((!hasValue && costumeViewData.MasterAvatarCostume.assetbundleName == "default") ? ((sbyte)((((int?)avatar.avatarCoordinateId).HasValue ? 1 : 0) ^ 1)) : 0));
					costumeViewData.IsSettingUp = (byte)b != 0;
					costumeViewData.IsSelected = (byte)b != 0;
					costumeDatas.Add(costumeViewData);
					if (num + 1L >= avatarCostumes.Length)
					{
						break;
					}
					num++;
				}
			}
			global::System.Collections.Generic.List<global::Sekai.AvatarSkinCell.AccessoryViewData> list2 = accessoryDatas;
			int count2 = list2.Count;
			list2.Clear();
			if (count2 > 0)
			{
				list2 = accessoryDatas;
			}
			list2.Add(AvatarSkinCell.AccessoryViewData.CreateUnset(!((int?)avatar.avatarAccessoryId).HasValue && !((int?)avatar.avatarCoordinateId).HasValue));
			UserAvatarAccessory[] avatarAccessories = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.avatarAccessories;
			if (avatarAccessories.Length >= 1)
			{
				long num2 = 0L;
				while (true)
				{
					AvatarSkinCell.AccessoryViewData accessoryViewData = new AvatarSkinCell.AccessoryViewData(avatarAccessories[(nint)num2]);
					bool hasValue2 = ((int?)avatar.avatarAccessoryId).HasValue;
					int valueOrDefault = ((int?)avatar.avatarAccessoryId).GetValueOrDefault();
					int accessoryId = accessoryViewData.AccessoryId;
					accessoryViewData.IsSettingUp = hasValue2 && accessoryId == valueOrDefault;
					accessoryViewData.IsSelected = hasValue2 && accessoryId == valueOrDefault;
					accessoryDatas.Add(accessoryViewData);
					if (num2 + 1L >= avatarAccessories.Length)
					{
						break;
					}
					num2++;
				}
			}
			global::System.Collections.Generic.List<global::Sekai.AvatarSkinCell.CoordinateViewData> list3 = coordinateDatas;
			int count3 = list3.Count;
			list3.Clear();
			if (count3 > 0)
			{
				list3 = coordinateDatas;
			}
			list3.Add(AvatarSkinCell.CoordinateViewData.CreateUnset(!((int?)avatar.avatarCoordinateId).HasValue));
			UserAvatarCoordinate[] avatarCoordinates = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.avatarCoordinates;
			if (avatarCoordinates.Length >= 1)
			{
				long num3 = 0L;
				while (true)
				{
					AvatarSkinCell.CoordinateViewData coordinateViewData = new AvatarSkinCell.CoordinateViewData(avatarCoordinates[(nint)num3]);
					bool hasValue3 = ((int?)avatar.avatarCoordinateId).HasValue;
					int valueOrDefault2 = ((int?)avatar.avatarCoordinateId).GetValueOrDefault();
					int coordinateId = coordinateViewData.CoordinateId;
					coordinateViewData.IsSettingUp = hasValue3 && coordinateId == valueOrDefault2;
					coordinateViewData.IsSelected = hasValue3 && coordinateId == valueOrDefault2;
					coordinateDatas.Add(coordinateViewData);
					if (num3 + 1L >= avatarCoordinates.Length)
					{
						break;
					}
					num3++;
				}
			}
			costumeDatas = costumeDatas.OrderBy((AvatarSkinCell.CostumeViewData x) => x.MasterAvatarCostume.seq).ToList();
			accessoryDatas = accessoryDatas.OrderBy((AvatarSkinCell.AccessoryViewData x) => x.Seq).ToList();
			coordinateDatas = coordinateDatas.OrderBy((AvatarSkinCell.CoordinateViewData x) => x.Seq).ToList();
		}

		private void InitializeList()
		{
			listView.OnInstantiate = OnInstantiateCell;
			listView.OnCreateCell = OnSetupCell;
			global::System.Collections.Generic.List<global::Sekai.AvatarSkinCell.ViewData> list = currentDatas;
			listView.CreateViewItem(list.Count);
			listView.SetContentPosition(global::UnityEngine.Vector2.zero);
		}

		private void RefreshList()
		{
			InitializeData();
			global::Sekai.UI.UIPartsTabGroup uIPartsTabGroup = tabGroup;
			uIPartsTabGroup.OnSelectCell(uIPartsTabGroup.CurrentSelectedIndex);
		}

		private void InitializeTab()
		{
			global::Sekai.UI.UIPartsTabGroup uIPartsTabGroup = tabGroup;
			currentSkinType = SkinType.Coordinate;
			uIPartsTabGroup.Setup(0);
			tabGroup.OnSelectCell = OnTabSelectIndexChanged;
			global::Sekai.UI.UIPartsTabGroup uIPartsTabGroup2 = tabGroup;
			uIPartsTabGroup2.OnSelectCell(uIPartsTabGroup2.CurrentSelectedIndex);
		}

		private void OnInstantiateCell(global::Sekai.UI.ListViewItem item)
		{
			(item as AvatarSkinCell).OnClick = OnClickCell;
		}

		private void OnSetupCell(global::Sekai.UI.ListViewItem item, int index)
		{
			AvatarSkinCell avatarSkinCell = item as AvatarSkinCell;
			avatarSkinCell.Setup(currentDatas[avatarSkinCell.CurrentIndex], newBadgeMaster);
		}

		private void OnClickCell(AvatarSkinCell cell)
		{
			AvatarSkinCell.ViewData viewData = currentData;
			global::System.Collections.Generic.List<global::Sekai.AvatarSkinCell.ViewData> list = currentDatas;
			if (viewData != null)
			{
				if (list[cell.CurrentIndex].GetResourceId() == currentData.GetResourceId())
				{
					return;
				}
				AvatarSkinCell.ViewData viewData2 = currentData;
				if (viewData2 != null)
				{
					viewData2.IsSelected = false;
				}
				list = currentDatas;
			}
			currentData = list[cell.CurrentIndex];
			currentData.IsSelected = true;
			listView.OnExcuteAllCell((global::Sekai.UI.ListViewItem item, int index) =>
			{
				(item as AvatarSkinCell).IsSelected = false;
			});
			cell.IsSelected = true;
			global::CP.SystemUtility.SafeCallback(action: OnChanged, param1: !currentData.IsSettingUp, param2: this);
		}

		private void OnTabSelectIndexChanged(int index)
		{
			global::System.Collections.Generic.List<global::Sekai.AvatarSkinCell.ViewData> list = currentDatas;
			currentSkinType = (SkinType)index;
			int count = list.Count;
			list.Clear();
			int num = ((count <= 0) ? index : ((int)currentSkinType));
			switch (num)
			{
			case 1:
				currentDatas.AddRange(costumeDatas);
				emptyMessage.SetWordingKey("MSG_NOTHING_COSTUME_ITEM");
				emptyMessage.UpdateWordingText();
				break;
			default:
				global::CP.LogUtility.LogError("このスキンタイプには対応していない. skinType." + (SkinType)num);
				break;
			case 2:
				currentDatas.AddRange(accessoryDatas);
				emptyMessage.SetWordingKey("MSG_NOTHING_ACCESSORY_ITEM");
				emptyMessage.UpdateWordingText();
				break;
			case 0:
				currentDatas.AddRange(coordinateDatas);
				emptyMessage.SetWordingKey("MSG_NOTHING_COORDINATE_ITEM");
				emptyMessage.UpdateWordingText();
				break;
			}
			currentData = currentDatas.FirstOrDefault((AvatarSkinCell.ViewData x) => x.IsSelected);
			bool flag = IsOnlyDefault();
			global::UnityEngine.GameObject gameObject = emptyMessage.gameObject;
			global::UnityEngine.GameObject gameObject2;
			bool active;
			if (flag)
			{
				gameObject.SetActive(value: true);
				gameObject2 = listView.gameObject;
				active = false;
			}
			else
			{
				gameObject.SetActive(value: false);
				gameObject2 = listView.gameObject;
				active = true;
			}
			gameObject2.SetActive(active);
			AvatarSkinCell.ViewData viewData = currentData;
			global::CP.SystemUtility.SafeCallback(OnChanged, viewData != null && !viewData.IsSettingUp, this);
			InitializeList();
			global::CP.SystemUtility.SafeCallback(OnTabChanged);
		}

		public override void Decide()
		{
			ExecuteAPI();
		}

		private void ExecuteAPI()
		{
			UserAvatarRequest userAvatarRequest = new UserAvatarRequest();
			UserAvatar avatar = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.avatar;
			userAvatarRequest.userId = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.Information.userGamedata.userId;
			userAvatarRequest.avatarSkinColorId = avatar.avatarSkinColorId;
			switch (currentSkinType)
			{
			case SkinType.Costume:
			{
				userAvatarRequest.avatarAccessoryId = avatar.avatarAccessoryId;
				int resourceId3 = currentData.GetResourceId();
				int? avatarCostumeId = null;
				avatarCostumeId = resourceId3;
				userAvatarRequest.avatarCoordinateId = null;
				userAvatarRequest.avatarCostumeId = avatarCostumeId;
				break;
			}
			case SkinType.Accessory:
			{
				if (currentData.GetResourceId() != -1)
				{
					int resourceId2 = currentData.GetResourceId();
					int? num2 = null;
					userAvatarRequest.avatarAccessoryId = resourceId2;
				}
				else
				{
					userAvatarRequest.avatarAccessoryId = null;
				}
				int? avatarCostumeId = avatar.avatarCostumeId;
				userAvatarRequest.avatarCoordinateId = null;
				userAvatarRequest.avatarCostumeId = avatarCostumeId;
				break;
			}
			case SkinType.Coordinate:
				userAvatarRequest.avatarCostumeId = null;
				userAvatarRequest.avatarAccessoryId = null;
				if (currentData.GetResourceId() != -1)
				{
					int resourceId = currentData.GetResourceId();
					int? num = null;
					userAvatarRequest.avatarCoordinateId = resourceId;
				}
				else
				{
					userAvatarRequest.avatarCoordinateId = null;
				}
				break;
			}
			PutUserAvatarAPI caller = new PutUserAvatarAPI(userAvatarRequest);
			APICoreParam aPICoreParam = APIExecutor.Instance.Execute(caller, OnFinishAPI, null, APICoreParam.AfterErrorDetectionType.RetryCancel, APICoreParam.AfterInterruptionType.Stay);
		}

		private void OnFinishAPI(APICore<UserAvatarRequest, UserAvatarResponse> param)
		{
			if (param.CurrentState == APIState.SuccessComplete)
			{
				RefreshList();
				global::CP.SystemUtility.SafeCallback(OnSetting);
			}
		}

		public override string GetName()
		{
			AvatarSkinCell.ViewData viewData = currentData;
			if (viewData != null)
			{
				return viewData.GetName();
			}
			return GetEmptyName();
		}

		public AvatarSkinCell.ViewData GetCurrentData()
		{
			return currentData;
		}

		public SkinType GetSkinType()
		{
			return currentSkinType;
		}

		public bool IsOnlyDefault()
		{
			return currentDatas.Count() < 2;
		}
	}
}
