using System;
using CP;
using Sekai.UI;
using Sekai.Utility;
using UnityEngine;

namespace Sekai
{
	public class AvatarMotionCell : global::Sekai.UI.ListViewItem
	{
		public class ViewData
		{
			public int AvatarMotionId { get; set; }

			public MasterAvatarMotion MasterAvatarMotion { get; set; }

			public UserAvatarMotion UserAvatarMotion { get; set; }

			public bool IsSelected { get; set; }

			public bool IsSettingUp { get; set; }

			public bool IsNew { get; set; }

			public int SettingNum { get; set; }

			private ViewData()
			{
			}

			public ViewData(UserAvatarMotion user)
			{
				int avatarMotionId = user.avatarMotionId;
				UserAvatarMotion = user;
				AvatarMotionId = avatarMotionId;
				MasterAvatarMotion = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAvatarMotion(user.avatarMotionId);
			}

			public ViewData(UserAvatarMotionFavorite user)
			{
				AvatarMotionId = user.avatarMotionId;
				UserAvatarMotion = global::CP.SingletonMonoBehaviour<global::Sekai.UserDataManager>.Instance.avatarMotions.FirstOrDefault((UserAvatarMotion x) =>
				{
					UserAvatarMotionFavorite userAvatarMotionFavorite = user;
					return x.avatarMotionId == userAvatarMotionFavorite.avatarMotionId;
				});
				MasterAvatarMotion = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAvatarMotion(user.avatarMotionId);
				int num = user.num;
				UserAvatarMotion userAvatarMotion = UserAvatarMotion;
				SettingNum = num;
				if (userAvatarMotion == null)
				{
					object[] array = new object[1];
					object obj = AvatarMotionId;
					if (obj != null)
					{
						array[0] = obj;
						global::CP.LogUtility.LogError("UserAvatarMotionFavoriteに対応するUserAvatarMotionが見つかりません. avatarMotionId.{0}", array);
					}
					else
					{
						array[0] = obj;
						global::CP.LogUtility.LogError("UserAvatarMotionFavoriteに対応するUserAvatarMotionが見つかりません. avatarMotionId.{0}", array);
					}
				}
			}

			public static ViewData CreateEmpty()
			{
				return new ViewData();
			}
		}

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.RectTransform thumbnailRoot;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject settingObject;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton button;

		[global::UnityEngine.SerializeField]
		internal global::UnityEngine.GameObject selectedObject;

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

		public global::System.Action<global::Sekai.AvatarMotionCell> OnClick { get; set; }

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
			global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(new UserResource(data.AvatarMotionId, "avatar_motion", 1, 1), thumbnailRoot).SetSizeDelta(thumbnailSize);
			settingObject.SetActive(data.IsSettingUp);
			selectedObject.SetActive(data.IsSelected);
			newObject.SetActive(data.IsNew);
			button.onClick.RemoveAllListeners();
			button.onClick.AddListener(OnClickCell);
		}

		private void OnClickCell()
		{
			global::CP.SystemUtility.SafeCallback(OnClick, this);
		}
	}
}
