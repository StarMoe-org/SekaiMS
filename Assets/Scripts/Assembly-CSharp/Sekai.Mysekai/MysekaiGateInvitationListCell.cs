using System;
using Sekai.Extensions;
using Sekai.Mysekai.ContentList;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public sealed class MysekaiGateInvitationListCell : global::UnityEngine.MonoBehaviour, IMysekaiGateListCell<MysekaiGateInvitationListCell.ViewData>
	{
		public class ViewData : IMysekaiGateListCellData
		{
			public bool InInvitation { get; }

			public bool IsSelected { get; }

			public global::System.Action OnSelected { get; }

			public global::Sekai.UserResource UserResource { get; }

			public ViewData(global::Sekai.UserResource userResource, bool inInvitation, bool isSelected, global::System.Action onSelected)
			{
				UserResource = userResource;
				OnSelected = onSelected;
				InInvitation = inInvitation;
				IsSelected = isSelected;
			}

			public void InvokeOnSelected()
			{
				OnSelected?.Invoke();
			}
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _button;

		[global::UnityEngine.SerializeField]
		private global::Sekai.Mysekai.ContentList.UIPartsItemThumbnailListViewItem _thumbnailListViewItem;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _inInvitationObj;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _selectedObj;

		public void Setup(int index, ViewData viewData)
		{
			_thumbnailListViewItem.Setup(index, viewData.UserResource, null);
			_inInvitationObj.SetActive(viewData.InInvitation);
			_selectedObj.SetActive(viewData.IsSelected);
			_button.RemoveAllAndAddListener(viewData.InvokeOnSelected);
		}
	}
}
