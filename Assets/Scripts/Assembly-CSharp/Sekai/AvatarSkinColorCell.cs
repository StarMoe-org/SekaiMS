using System;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai
{
	public class AvatarSkinColorCell : global::Sekai.UI.ListViewItem
	{
		public class ViewData
		{
			public int AvatarSkinColorId { get; set; }

			public MasterAvatarSkinColor MasterAvatarSkinColor { get; set; }

			public UserAvatarSkinColor UserAvatarSkinColor { get; set; }

			public bool IsSelected { get; set; }

			public bool IsSettingUp { get; set; }

			public ViewData(UserAvatarSkinColor user)
			{
				int avatarSkinColorId = user.avatarSkinColorId;
				UserAvatarSkinColor = user;
				AvatarSkinColorId = avatarSkinColorId;
				MasterAvatarSkinColor = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterAvatarSkinColor(user.avatarSkinColorId);
			}
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage thumbnail;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject settingObject;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton button;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject selectedObject;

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

		public global::System.Action<global::Sekai.AvatarSkinColorCell> OnClick { get; set; }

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

		public void Setup(ViewData data)
		{
			viewData = data;
			MasterAvatarSkinColor masterAvatarSkinColor = data.MasterAvatarSkinColor;
			thumbnail.color = masterAvatarSkinColor.Color;
			settingObject.SetActive(data.IsSettingUp);
			selectedObject.SetActive(data.IsSelected);
			button.onClick.RemoveAllListeners();
			button.onClick.AddListener(OnClickCell);
		}

		private void OnClickCell()
		{
			global::CP.SystemUtility.SafeCallback(OnClick, this);
		}
	}
}
