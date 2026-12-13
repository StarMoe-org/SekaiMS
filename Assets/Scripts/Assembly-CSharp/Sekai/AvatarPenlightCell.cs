using System;
using CP;
using Sekai.UI;
using Sekai.Utility;
using UnityEngine;

namespace Sekai
{
	public class AvatarPenlightCell : global::Sekai.UI.ListViewItem
	{
		public class ViewData
		{
			public int PenlightId { get; set; }

			public MasterPenlight MasterPenlight { get; set; }

			public UserPenlight UserPenlight { get; set; }

			public bool IsSelected { get; set; }

			public bool IsSettingUp { get; set; }

			public bool IsNew { get; set; }

			public ViewData(UserPenlight user)
			{
				int penlightId = user.penlightId;
				UserPenlight = user;
				PenlightId = penlightId;
				MasterPenlight = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterPenlight(user.penlightId);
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

		public global::System.Action<global::Sekai.AvatarPenlightCell> OnClick { get; set; }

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
			global::Sekai.Utility.ResourceBoxUtility.CreateThumbnail(new UserResource(data.PenlightId, "penlight", 1, 1), thumbnailRoot).SetSizeDelta(thumbnailSize);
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
