using System;
using CP;
using Sekai.UI;
using Sekai.Utility;
using UnityEngine;

namespace Sekai
{
	public class AvatarSkinCell : global::Sekai.UI.ListViewItem
	{
		public abstract class ViewData
		{
			public bool IsSelected { get; set; }

			public bool IsSettingUp { get; set; }

			public bool IsNew { get; set; }

			public abstract int GetResourceId();

			public abstract string GetResourceType();

			public abstract string GetName();
		}

		public class CostumeViewData : ViewData
		{
			public int CostumeId { get; set; }

			public MasterAvatarCostume MasterAvatarCostume { get; set; }

			public int Seq { get; set; }

			public CostumeViewData(UserAvatarCostume user)
			{
				CostumeId = user.avatarCostumeId;
				MasterAvatarCostume = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAvatarCostume(user.avatarCostumeId);
			}

			public override int GetResourceId()
			{
				return CostumeId;
			}

			public override string GetResourceType()
			{
				return "avatar_costume";
			}

			public override string GetName()
			{
				return MasterAvatarCostume.name;
			}
		}

		public class AccessoryViewData : ViewData
		{
			public int AccessoryId { get; set; }

			public MasterAvatarAccessory MasterAvatarAccessory { get; set; }

			public int Seq { get; set; }

			public AccessoryViewData(UserAvatarAccessory user)
			{
				AccessoryId = user.avatarAccessoryId;
				MasterAvatarAccessory = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAvatarAccessory(user.avatarAccessoryId);
				Seq = MasterAvatarAccessory.seq;
			}

			private AccessoryViewData()
			{
			}

			public static AccessoryViewData CreateUnset(bool isSettingUp)
			{
				AccessoryViewData accessoryViewData = new AccessoryViewData();
				accessoryViewData.IsSettingUp = isSettingUp;
				accessoryViewData.IsSelected = isSettingUp;
				accessoryViewData.Seq = -1;
				accessoryViewData.AccessoryId = -1;
				return accessoryViewData;
			}

			public override int GetResourceId()
			{
				return AccessoryId;
			}

			public override string GetResourceType()
			{
				return "avatar_accessory";
			}

			public override string GetName()
			{
				MasterAvatarAccessory masterAvatarAccessory = MasterAvatarAccessory;
				return (masterAvatarAccessory != null) ? masterAvatarAccessory.name : "未設定";
			}
		}

		public class CoordinateViewData : ViewData
		{
			public int CoordinateId { get; set; }

			public MasterAvatarCoordinate MasterAvatarCoordinate { get; set; }

			public int Seq { get; set; }

			public CoordinateViewData(UserAvatarCoordinate user)
			{
				CoordinateId = user.avatarCoordinateId;
				MasterAvatarCoordinate = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAvatarCoordinate(user.avatarCoordinateId);
				Seq = MasterAvatarCoordinate.seq;
			}

			private CoordinateViewData()
			{
			}

			public static CoordinateViewData CreateUnset(bool isSettingUp)
			{
				CoordinateViewData coordinateViewData = new CoordinateViewData();
				coordinateViewData.IsSettingUp = isSettingUp;
				coordinateViewData.IsSelected = isSettingUp;
				coordinateViewData.Seq = -1;
				coordinateViewData.CoordinateId = -1;
				return coordinateViewData;
			}

			public override int GetResourceId()
			{
				return CoordinateId;
			}

			public override string GetResourceType()
			{
				return "avatar_coordinate";
			}

			public override string GetName()
			{
				MasterAvatarCoordinate masterAvatarCoordinate = MasterAvatarCoordinate;
				return (masterAvatarCoordinate != null) ? masterAvatarCoordinate.name : "未設定";
			}
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform thumbnailRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject settingObject;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton button;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject selectedObject;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject newObject;

		[global::UnityEngine.SerializeField]
		protected TweenRotation refTween;

		private global::UnityEngine.Vector2 thumbnailSize = new global::UnityEngine.Vector2
		{
			x = 156f,
			y = 156f
		};

		private ViewData viewData;

		public bool IsSelected
		{
			get
			{
				return selectedObject.activeSelf;
			}
			set
			{
				selectedObject.SetActive(value);
			}
		}

		public ViewData Data => viewData;

		public global::System.Action<global::Sekai.AvatarSkinCell> OnClick { get; set; }

		public bool IsSettingUp
		{
			get
			{
				return settingObject.activeSelf;
			}
			set
			{
				settingObject.SetActive(value);
			}
		}

		public void Setup(ViewData data, TweenRotation masterBadgeTween)
		{
			refTween.ReferenceTween = masterBadgeTween;
			viewData = data;
			UserResource resource = new UserResource(data.GetResourceId(), data.GetResourceType(), 1, 1);
			settingObject.SetActive(data.IsSettingUp);
			selectedObject.SetActive(data.IsSelected);
			newObject.SetActive(data.IsNew);
			button.onClick.RemoveAllListeners();
			button.onClick.AddListener(OnClickCell);
			global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(resource, thumbnailRoot).SetSizeDelta(thumbnailSize);
		}

		private void OnClickCell()
		{
			global::CP.SystemUtility.SafeCallback(OnClick, this);
		}
	}
}
