using System;
using System.Collections.Generic;
using CP;
using Sekai.UI;
using UnityEngine;

namespace Sekai.Mysekai
{
	public class MysekaiDeliveryCharacterCellGroup : global::UnityEngine.MonoBehaviour
	{
		[global::UnityEngine.SerializeField]
		private global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiDeliveryCharacterCell> _cellList = new global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiDeliveryCharacterCell>();

		[global::UnityEngine.SerializeField]
		private global::Sekai.UI.CustomTextMesh _itemNameText;

		private int _selectedCellIndex;

		private global::System.Action<int> _onClick;

		private global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiDeliveryCharacterCell.ViewData> _cellViewDataList;

		public void Setup(global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiDeliveryCharacterCell.ViewData> cellViewDataList)
		{
			if (cellViewDataList.Count >= 3)
			{
				global::UnityEngine.Debug.LogError($"[{typeof(MysekaiDeliveryCharacterCellGroup)}] 開催中の誕生日イベントのデータが2つより多く存在しています");
			}
			_cellViewDataList = cellViewDataList;
			int num = _cellViewDataList.FindIndex((MysekaiDeliveryCharacterCell.ViewData data) => data.Selected);
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiDeliveryCharacterCell> cellList = _cellList;
			_selectedCellIndex = ((num != -1) ? num : 0);
			foreach (MysekaiDeliveryCharacterCell item in cellList)
			{
				item.SetActive(isActive: false);
			}
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiDeliveryCharacterCell.ViewData> cellViewDataList2 = _cellViewDataList;
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiDeliveryCharacterCell> cellList2 = _cellList;
			int count = cellViewDataList2.Count;
			int count2 = cellList2.Count;
			if (((count >= count2) ? count2 : count) >= 1)
			{
				int num2 = 0;
				while (true)
				{
					cellList2[num2].SetActive(isActive: true);
					_cellList[num2].Setup(_cellViewDataList[num2], num2, HandleClick);
					_cellList[num2].SetSelected(_cellViewDataList[num2].Selected);
					if (((count >= count2) ? count2 : count) == num2 + 1)
					{
						break;
					}
					cellList2 = _cellList;
					num2++;
				}
				SetItemNameText();
			}
			else
			{
				SetItemNameText();
			}
		}

		public void UpdateView(global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiDeliveryCharacterCell.ViewData> cellViewDataList)
		{
			global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiDeliveryCharacterCell> cellList = _cellList;
			int count = cellViewDataList.Count;
			int count2 = cellList.Count;
			if (((count >= count2) ? count2 : count) < 1)
			{
				return;
			}
			int num = 0;
			while (true)
			{
				cellList[num].SetMaterialCount(cellViewDataList[num].Quantity);
				if (((count >= count2) ? count2 : count) == num + 1)
				{
					break;
				}
				cellList = _cellList;
				num++;
			}
		}

		public void Dispose()
		{
			foreach (MysekaiDeliveryCharacterCell cell in _cellList)
			{
				cell.Dispose();
			}
			_onClick = null;
		}

		public void RegisterCharacterChangeAction(global::System.Action<int> action)
		{
			_onClick = null;
			global::System.Delegate obj = global::System.Delegate.Combine(_onClick, action);
			if (obj is not null)
			{
				if (!(obj is global::System.Action<int> onClick))
				{
					throw new global::System.InvalidCastException();
				}
				_onClick = onClick;
				if (!(obj is global::System.Action<int>))
				{
					throw new global::System.InvalidCastException();
				}
			}
			else
			{
				_onClick = null;
			}
		}

		public void SetActive(bool isActive)
		{
			gameObject.SetActive(isActive);
		}

		public void SetEnabled(bool isEnabled)
		{
			foreach (MysekaiDeliveryCharacterCell cell in _cellList)
			{
				cell.SetEnabled(isEnabled);
			}
		}

		private void HandleClick(int nextSelectCellIndex)
		{
			int selectedCellIndex = _selectedCellIndex;
			if (selectedCellIndex != nextSelectCellIndex)
			{
				global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiDeliveryCharacterCell> cellList = _cellList;
				if (cellList.Count > nextSelectCellIndex)
				{
					cellList[selectedCellIndex].SetSelected(isSelected: false);
					_cellViewDataList[_selectedCellIndex].Selected = false;
					global::System.Collections.Generic.List<global::Sekai.Mysekai.MysekaiDeliveryCharacterCell> cellList2 = _cellList;
					_selectedCellIndex = nextSelectCellIndex;
					cellList2[nextSelectCellIndex].SetSelected(isSelected: true);
					_cellViewDataList[_selectedCellIndex].Selected = true;
					SetItemNameText();
					_onClick?.Invoke(_selectedCellIndex);
				}
			}
		}

		private void SetItemNameText()
		{
			global::Sekai.MasterMaterial masterMaterial = global::CP.SingletonMonoBehaviour<global::Sekai.MasterDataManager>.Instance.GetMasterMaterial(_cellList[_selectedCellIndex]._viewData.MaterialId);
			_itemNameText.SetText(masterMaterial.name);
		}
	}
}
