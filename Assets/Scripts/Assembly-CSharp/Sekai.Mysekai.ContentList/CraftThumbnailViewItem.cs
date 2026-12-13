using System;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai.ContentList
{
	public class CraftThumbnailViewItem : global::Sekai.UI.ListViewItem
	{
		[global::UnityEngine.SerializeField]
		private global::Sekai.UIPartsItemThumbnail _thumbnail;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _selected;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _missionLabel;

		public global::System.Action OnClick { get; private set; }

		public void Setup(global::Sekai.UserResource userResource, global::System.Action<global::Sekai.UserResource> onClick, bool isSetDisableCover, bool isMission, global::System.Action<global::Sekai.AssetManager.BundleElement> onSuccess = null, global::System.Action<global::Sekai.AssetManager.BundleElement> onError = null)
		{
			RefreshLabel(isSetDisableCover, isMission);
			_thumbnail.Setup(userResource, onSuccess, onError, onClick);
			OnClick = () =>
			{
				onClick(userResource);
			};
		}

		private void RefreshLabel(bool isSetDisableCover, bool isMission)
		{
			_thumbnail.SetDisableCover(isSetDisableCover);
			_missionLabel.SetActive(isMission);
		}

		public void SwitchMissionLabel(bool isMission)
		{
			_missionLabel.SetActive(isMission);
		}

		private void SetDisableCover(bool isSetDisableCover)
		{
			_thumbnail.SetDisableCover(isSetDisableCover);
		}

		public void UpdateView(int count, bool isSetDisableCover, bool isMission)
		{
			_thumbnail.SetupCountText(count);
			_thumbnail.VisibleInnerText = true;
			RefreshLabel(isSetDisableCover, isMission);
		}

		public void SetSelected(bool isSelected)
		{
			_selected.SetActive(isSelected);
		}
	}
}
