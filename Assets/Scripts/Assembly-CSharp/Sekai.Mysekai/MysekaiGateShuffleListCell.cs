using System;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiGateShuffleListCell : global::UnityEngine.MonoBehaviour, IMysekaiGateListCell<MysekaiGateShuffleListCell.ViewData>
	{
		public class ViewData : IMysekaiGateListCellData
		{
			public int GateId { get; }

			public string GateName { get; }

			public bool IsSettingArea { get; }

			public bool IsSelected { get; }

			public bool CanSelect { get; }

			public global::System.Action<int> OnSelected { get; }

			public string ThumbnailAssetBundleName { get; }

			public string ThumbnailFileName { get; }

			public ViewData(int gateId, string gateName, bool isSettingArea, bool isSelected, bool canSelect, global::System.Action<int> onSelected, string thumbnailAssetBundleName, string thumbnailFileName)
			{
				GateId = gateId;
				GateName = gateName;
				IsSettingArea = isSettingArea;
				IsSelected = isSelected;
				OnSelected = onSelected;
				CanSelect = canSelect;
				ThumbnailAssetBundleName = thumbnailAssetBundleName;
				ThumbnailFileName = thumbnailFileName;
			}

			public void InvokeOnSelected()
			{
				OnSelected?.Invoke(GateId);
			}
		}

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomButton _button;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _gateNameText;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader _textureLoader;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _inSetupObj;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _selectedObj;

		public void Setup(int index, ViewData viewData)
		{
			_gateNameText.SetText(viewData.GateName);
			_textureLoader.Load(viewData.ThumbnailAssetBundleName, viewData.ThumbnailFileName);
			_inSetupObj.SetActive(viewData.IsSettingArea);
			_selectedObj.SetActive(viewData.IsSelected);
			_button.RemoveAllAndAddListener(viewData.InvokeOnSelected);
			_button.enabled = viewData.CanSelect;
		}
	}
}
