using System;
using Sekai.Extensions;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiGateUnitListCell : global::UnityEngine.MonoBehaviour, IMysekaiGateListCell<MysekaiGateUnitListCell.ViewData>
	{
		public class ViewData : IMysekaiGateListCellData
		{
			public int GateId { get; }

			public global::Sekai.UnitType UnitType { get; }

			public bool IsSettingArea { get; }

			public bool IsSelected { get; }

			public bool CanSelect { get; }

			public global::System.Action<int> OnSelected { get; }

			public string ThumbnailAssetBundleName { get; }

			public string ThumbnailFileName { get; }

			public ViewData(int gateId, global::Sekai.UnitType unitType, bool isSettingArea, bool isSelected, bool canSelect, global::System.Action<int> onSelected, string thumbnailAssetBundleName, string thumbnailFileName)
			{
				GateId = gateId;
				UnitType = unitType;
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
		private global::Sekai.UnitLogoLoader _unitLogoLoader;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.UITextureLoader _textureLoader;

		[global::UnityEngine.SerializeField]
		private global::UnityEngine.GameObject _inSetupObj;

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomImage _selectedObj;

		public void Setup(int index, ViewData viewData)
		{
			_unitLogoLoader.Load(viewData.UnitType);
			_textureLoader.Load(viewData.ThumbnailAssetBundleName, viewData.ThumbnailFileName);
			_inSetupObj.SetActive(viewData.IsSettingArea);
			_selectedObj.SetActive(viewData.IsSelected);
			_button.RemoveAllAndAddListener(viewData.InvokeOnSelected);
			_button.enabled = viewData.CanSelect;
		}
	}
}
